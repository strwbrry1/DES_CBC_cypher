using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace DES_CBC_cypher.Services
{
    public class DesCbcFileService
    {
        private const int BlockSize = 8;

        private const long MinimumFileSize = 1024;

        // Сигнатура формата зашифрованного файла.
        private static readonly byte[] Magic =
            Encoding.ASCII.GetBytes("DES-CBC1");

        // Размер заголовка:
        // 8 байт сигнатура
        // 4 байта количество итераций
        // 16 байт соль
        // 8 байт IV
        private const int HeaderSize = 36;

        // =====================================================
        // ШИФРОВАНИЕ ФАЙЛА
        // =====================================================

        public void EncryptFile(
            string sourcePath,
            string destinationPath,
            string password,
            IProgress<int>? progress = null,
            CancellationToken cancellationToken = default)
        {
            ValidatePaths(sourcePath, destinationPath);

            using FileStream source = new FileStream(
                sourcePath,
                FileMode.Open,
                FileAccess.Read,
                FileShare.Read);

            if (source.Length < MinimumFileSize)
            {
                throw new InvalidOperationException(
                    "Размер исходного файла должен быть не менее 1024 байт.");
            }

            long sourceLength = source.Length;

            // Создаём случайную соль и IV.
            byte[] salt = RandomNumberGenerator.GetBytes(
                PasswordKeyDerivation.SaltSize);

            byte[] iv = RandomNumberGenerator.GetBytes(BlockSize);

            // Получаем ключ для DES.
            byte[] key = PasswordKeyDerivation.DeriveKey(
                password,
                salt);

            string temporaryPath =
                CreateTemporaryPath(destinationPath);

            try
            {
                DesCore des = new DesCore(key);

                byte[] previousBlock = iv;

                using (FileStream destination = new FileStream(
                    temporaryPath,
                    FileMode.Create,
                    FileAccess.Write,
                    FileShare.None))
                {
                    // Записываем заголовок.
                    destination.Write(Magic, 0, Magic.Length);

                    byte[] iterationsBytes = new byte[4];

                    BinaryPrimitives.WriteInt32BigEndian(
                        iterationsBytes,
                        PasswordKeyDerivation.Iterations);

                    destination.Write(
                        iterationsBytes,
                        0,
                        iterationsBytes.Length);

                    destination.Write(salt, 0, salt.Length);

                    destination.Write(iv, 0, iv.Length);

                    long processedBytes = 0;
                    byte[] encryptedBlock;
                    while (true)
                    {
                        cancellationToken.ThrowIfCancellationRequested();

                        byte[] block = new byte[BlockSize];

                        // Читаем до восьми байтов.
                        int bytesRead = ReadUpToBlock(
                            source,
                            block);

                        // Полный блок.
                        if (bytesRead == BlockSize)
                        {
                            processedBytes += BlockSize;

                            EncryptCbcBlock(
                            des,
                            block,
                            previousBlock,
                            destination,
                            out encryptedBlock);

                            previousBlock = encryptedBlock;

                            ReportProgress(
                                progress,
                                processedBytes,
                                sourceLength);

                            continue;
                        }

                        // Если прочитан неполный блок,
                        // дополняем его по PKCS#7.
                        int paddingLength =
                            BlockSize - bytesRead;

                        for (int i = bytesRead;
                             i < BlockSize;
                             i++)
                        {
                            block[i] = (byte)paddingLength;
                        }

                        processedBytes += bytesRead;

                        EncryptCbcBlock(
                            des,
                            block,
                            previousBlock,
                            destination,
                            out encryptedBlock);

                        previousBlock = encryptedBlock;

                        break;
                    }

                    // Сбрасываем данные на диск.
                    destination.Flush(true);
                }

                // После успешного шифрования перемещаем
                // временный файл в выбранное место.
                File.Move(
                    temporaryPath,
                    destinationPath,
                    true);

                progress?.Report(100);
            }
            finally
            {
                CryptographicOperations.ZeroMemory(key);

                // Удаляем временный файл при ошибке.
                if (File.Exists(temporaryPath))
                {
                    File.Delete(temporaryPath);
                }
            }
        }

        // Шифрование одного блока CBC.
        private static void EncryptCbcBlock(
            DesCore des,
            byte[] plaintext,
            byte[] previousBlock,
            Stream destination,
            out byte[] encryptedBlock)
        {
            // P[i] XOR C[i-1].
            byte[] mixed = Xor(
                plaintext,
                previousBlock);

            // DES(K, mixed).
            encryptedBlock = des.EncryptBlock(mixed);

            // Сохраняем результат.
            destination.Write(
                encryptedBlock,
                0,
                encryptedBlock.Length);
        }

        // =====================================================
        // РАСШИФРОВАНИЕ ФАЙЛА
        // =====================================================

        public void DecryptFile(
            string sourcePath,
            string destinationPath,
            string password,
            IProgress<int>? progress = null,
            CancellationToken cancellationToken = default)
        {
            ValidatePaths(sourcePath, destinationPath);

            using FileStream source = new FileStream(
                sourcePath,
                FileMode.Open,
                FileAccess.Read,
                FileShare.Read);
            if (source.Length < MinimumFileSize)
            {
                throw new InvalidOperationException(
                    "Размер зашифрованного файла должен быть " +
                    "не менее 1024 байт.");
            }
            if (source.Length < HeaderSize + BlockSize)
            {
                throw new InvalidDataException(
                    "Файл слишком мал или имеет некорректный формат.");
            }

            // Считываем сигнатуру.
            byte[] magic = ReadExactly(source, Magic.Length);

            if (!magic.SequenceEqual(Magic))
            {
                throw new InvalidDataException(
                    "Выбранный файл не является файлом DES-CBC.");
            }

            // Считываем число итераций PBKDF2.
            byte[] iterationBytes = ReadExactly(source, 4);

            int iterations =
                BinaryPrimitives.ReadInt32BigEndian(iterationBytes);

            if (iterations != PasswordKeyDerivation.Iterations)
            {
                throw new InvalidDataException(
                    "Неизвестная версия параметров файла.");
            }

            // Получаем соль и IV.
            byte[] salt = ReadExactly(
                source,
                PasswordKeyDerivation.SaltSize);

            byte[] iv = ReadExactly(
                source,
                BlockSize);

            long ciphertextLength =
                source.Length - HeaderSize;

            // Шифротекст должен содержать полные DES-блоки.
            if (ciphertextLength == 0 ||
                ciphertextLength % BlockSize != 0)
            {
                throw new InvalidDataException(
                    "Размер зашифрованных данных некорректен.");
            }

            long blockCount =
                ciphertextLength / BlockSize;

            byte[] key = PasswordKeyDerivation.DeriveKey(
                password,
                salt);

            string temporaryPath =
                CreateTemporaryPath(destinationPath);

            try
            {
                DesCore des = new DesCore(key);

                byte[] previousBlock = iv;

                byte[]? lastPlainBlock = null;

                using (FileStream destination = new FileStream(
                    temporaryPath,
                    FileMode.Create,
                    FileAccess.Write,
                    FileShare.None))
                {
                    for (long i = 0; i < blockCount; i++)
                    {
                        cancellationToken.ThrowIfCancellationRequested();

                        // Получаем текущий блок шифротекста.
                        byte[] cipherBlock =
                            ReadExactly(source, BlockSize);

                        // Выполняем DES-расшифрование.
                        byte[] decrypted =
                            des.DecryptBlock(cipherBlock);

                        // P[i] = D(C[i]) XOR C[i-1].
                        byte[] plainBlock = Xor(
                            decrypted,
                            previousBlock);

                        // Предыдущий блок шифротекста
                        // становится текущим.
                        previousBlock = cipherBlock;

                        // Последний блок пока не записываем:
                        // необходимо проверить PKCS#7.
                        if (lastPlainBlock != null)
                        {
                            destination.Write(
                                lastPlainBlock,
                                0,
                                lastPlainBlock.Length);
                        }

                        lastPlainBlock = plainBlock;

                        ReportProgress(
                            progress,
                            (i + 1) * BlockSize,
                            ciphertextLength);
                    }

                    // Проверяем дополнение последнего блока.
                    ValidatePadding(lastPlainBlock!);

                    int paddingLength =
                        lastPlainBlock![BlockSize - 1];

                    long plainLength =
                        (blockCount - 1) * BlockSize +
                        BlockSize -
                        paddingLength;

                    if (plainLength < MinimumFileSize)
                    {
                        throw new InvalidDataException(
                            "Размер расшифрованного файла должен " +
                            "быть не менее 1024 байт.");
                    }

                    // Записываем только полезную часть последнего блока.
                    int lastBlockLength =
                        BlockSize - paddingLength;

                    destination.Write(
                        lastPlainBlock,
                        0,
                        lastBlockLength);

                    destination.Flush(true);
                }

                // Записываем конечный результат.
                File.Move(
                    temporaryPath,
                    destinationPath,
                    true);

                progress?.Report(100);
            }
            finally
            {
                CryptographicOperations.ZeroMemory(key);

                if (File.Exists(temporaryPath))
                {
                    File.Delete(temporaryPath);
                }
            }
        }

        // =====================================================
        // ПРОВЕРКА PKCS#7
        // =====================================================

        private static void ValidatePadding(byte[] block)
        {
            if (block == null || block.Length != BlockSize)
            {
                throw new InvalidDataException(
                    "Некорректный последний блок.");
            }

            int paddingLength =
                block[BlockSize - 1];

            // Допустимое дополнение: от 1 до 8 байт.
            if (paddingLength < 1 ||
                paddingLength > BlockSize)
            {
                throw new CryptographicException(
                    "Неверный пароль или повреждённый файл.");
            }

            // Все байты дополнения должны совпадать.
            int difference = 0;

            for (int i = BlockSize - paddingLength;
                 i < BlockSize;
                 i++)
            {
                difference |= block[i] ^ paddingLength;
            }

            if (difference != 0)
            {
                throw new CryptographicException(
                    "Неверный пароль или повреждённый файл.");
            }
        }

        // =====================================================
        // ВСПОМОГАТЕЛЬНЫЕ МЕТОДЫ
        // =====================================================

        // XOR двух восьмибайтовых блоков.
        private static byte[] Xor(
            byte[] first,
            byte[] second)
        {
            byte[] result = new byte[BlockSize];

            for (int i = 0; i < BlockSize; i++)
            {
                result[i] = (byte)(
                    first[i] ^ second[i]);
            }

            return result;
        }

        // Чтение максимум восьми байтов.
        private static int ReadUpToBlock(
            Stream stream,
            byte[] buffer)
        {
            int totalRead = 0;

            while (totalRead < BlockSize)
            {
                int read = stream.Read(
                    buffer,
                    totalRead,
                    BlockSize - totalRead);

                if (read == 0)
                    break;

                totalRead += read;
            }

            return totalRead;
        }

        // Чтение строго заданного количества байтов.
        private static byte[] ReadExactly(
            Stream stream,
            int count)
        {
            byte[] result = new byte[count];

            int totalRead = 0;

            while (totalRead < count)
            {
                int read = stream.Read(
                    result,
                    totalRead,
                    count - totalRead);

                if (read == 0)
                {
                    throw new EndOfStreamException(
                        "Неожиданный конец файла.");
                }

                totalRead += read;
            }

            return result;
        }

        // Проверка путей.
        private static void ValidatePaths(
            string sourcePath,
            string destinationPath)
        {
            if (string.IsNullOrWhiteSpace(sourcePath) ||
                string.IsNullOrWhiteSpace(destinationPath))
            {
                throw new ArgumentException(
                    "Необходимо выбрать исходный файл " +
                    "и файл назначения.");
            }

            string source = Path.GetFullPath(sourcePath);
            string destination = Path.GetFullPath(destinationPath);

            if (string.Equals(
                source,
                destination,
                StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException(
                    "Исходный файл и файл назначения " +
                    "не должны совпадать.");
            }

            if (!File.Exists(source))
            {
                throw new FileNotFoundException(
                    "Исходный файл не найден.");
            }

            string? directory =
                Path.GetDirectoryName(destination);

            if (string.IsNullOrEmpty(directory))
            {
                throw new ArgumentException(
                    "Некорректный путь к файлу назначения.");
            }

            Directory.CreateDirectory(directory);
        }

        // Создаёт временный файл в каталоге назначения.
        private static string CreateTemporaryPath(
            string destinationPath)
        {
            string directory =
                Path.GetDirectoryName(destinationPath)!;

            string fileName =
                Path.GetFileName(destinationPath);

            return Path.Combine(
                directory,
                fileName + "." +
                Guid.NewGuid().ToString("N") +
                ".tmp");
        }

        // Обновление индикатора выполнения.
        private static void ReportProgress(
            IProgress<int>? progress,
            long processed,
            long total)
        {
            if (total <= 0)
                return;

            int percentage = (int)(
                (double)processed / total * 100);

            progress?.Report(
                Math.Clamp(percentage, 0, 100));
        }
    }
}
