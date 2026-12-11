using DES_CBC_cypher.Forms;
using DES_CBC_cypher.Services;
using System.Text;

namespace DES_CBC_cypher
{
    public partial class FormMain : Form
    {
        private readonly DesCbcFileService _cipher = new();

        private bool _isBusy = false;

        public FormMain()
        {
            InitializeComponent();

            Text = "Шифрование файлов — DES CBC";

            // Настройка диалогов.
            openFileDialogSource.Title =
                "Выбор исходного файла";

            openFileDialogSource.Filter =
                "Все файлы (*.*)|*.*";

            openFileDialogSource.CheckFileExists = true;

            openFileDialogPassword.Title =
                "Выбор файла с паролем";

            openFileDialogPassword.Filter =
                "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*";

            openFileDialogPassword.CheckFileExists = true;

            saveFileDialogDestination.Title =
                "Выбор файла назначения";

            saveFileDialogDestination.Filter =
                "Все файлы (*.*)|*.*";

            saveFileDialogDestination.OverwritePrompt = true;

            // Настройка TextBox.
            textBoxSourcePath.ReadOnly = true;
            textBoxDestinationPath.ReadOnly = true;
            textBoxPasswordFile.ReadOnly = true;

            textBoxPassword.UseSystemPasswordChar = true;

            // Начальные значения.
            radioEncrypt.Checked = true;
            radioPasswordKeyboard.Checked = true;

            progressBar.Minimum = 0;
            progressBar.Maximum = 100;
            progressBar.Value = 0;

            labelStatus.Text = "Ожидание";

            UpdatePasswordMode();

            // Подключение событий.
            buttonSelectSource.Click += buttonSelectSource_Click;
            buttonSelectDestination.Click += buttonSelectDestination_Click;
            buttonSelectPasswordFile.Click += buttonSelectPasswordFile_Click;

            buttonExecute.Click += buttonExecute_Click;
            buttonTestDes.Click += buttonTestDes_Click;

            radioPasswordKeyboard.CheckedChanged +=
                radioPassword_CheckedChanged;

            radioEncrypt.CheckedChanged +=
                radioOperation_CheckedChanged;

            radioDecrypt.CheckedChanged +=
                radioOperation_CheckedChanged;

            menuAbout.Click += menuAbout_Click;
            menuExit.Click += menuExit_Click;
        }

        // =====================================================
        // ВЫБОР ИСХОДНОГО ФАЙЛА
        // =====================================================

        private void buttonSelectSource_Click(
            object? sender,
            EventArgs e)
        {
            if (openFileDialogSource.ShowDialog() !=
                DialogResult.OK)
            {
                return;
            }

            try
            {
                FileInfo info =
                    new FileInfo(openFileDialogSource.FileName);

                if (info.Length < 1024)
                {
                    MessageBox.Show(
                        "Размер исходного файла должен быть " +
                        "не менее 1024 байт.",
                        "Недопустимый размер",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                textBoxSourcePath.Text = info.FullName;

                // Сбрасываем предыдущий путь назначения.
                textBoxDestinationPath.Clear();

                labelStatus.Text =
                    $"Выбран файл: {info.Name}, " +
                    $"размер: {info.Length} байт";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось открыть информацию о файле:\n" +
                    ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // =====================================================
        // ВЫБОР ФАЙЛА НАЗНАЧЕНИЯ
        // =====================================================

        private void buttonSelectDestination_Click(
            object? sender,
            EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(
                textBoxSourcePath.Text))
            {
                MessageBox.Show(
                    "Сначала выберите исходный файл.",
                    "Внимание",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            string sourceName =
                Path.GetFileName(textBoxSourcePath.Text);

            if (radioEncrypt.Checked)
            {
                saveFileDialogDestination.FileName =
                    sourceName + ".des";
            }
            else
            {
                string defaultName = sourceName.EndsWith(
                    ".des",
                    StringComparison.OrdinalIgnoreCase)
                    ? Path.GetFileNameWithoutExtension(sourceName)
                    : sourceName + ".decrypted";

                saveFileDialogDestination.FileName =
                    defaultName;
            }

            if (saveFileDialogDestination.ShowDialog() !=
                DialogResult.OK)
            {
                return;
            }

            textBoxDestinationPath.Text =
                saveFileDialogDestination.FileName;
        }

        // =====================================================
        // ВЫБОР ФАЙЛА С ПАРОЛЕМ
        // =====================================================

        private void buttonSelectPasswordFile_Click(
            object? sender,
            EventArgs e)
        {
            if (openFileDialogPassword.ShowDialog() !=
                DialogResult.OK)
            {
                return;
            }

            textBoxPasswordFile.Text =
                openFileDialogPassword.FileName;
        }

        // =====================================================
        // ПЕРЕКЛЮЧЕНИЕ РЕЖИМА ВВОДА ПАРОЛЯ
        // =====================================================

        private void radioPassword_CheckedChanged(
            object? sender,
            EventArgs e)
        {
            UpdatePasswordMode();
        }

        private void UpdatePasswordMode()
        {
            bool keyboardMode =
                radioPasswordKeyboard.Checked;

            textBoxPassword.Enabled = keyboardMode;

            buttonSelectPasswordFile.Enabled =
                !keyboardMode;

            textBoxPasswordFile.Enabled =
                !keyboardMode;
        }

        // =====================================================
        // ИЗМЕНЕНИЕ РЕЖИМА РАБОТЫ
        // =====================================================

        private void radioOperation_CheckedChanged(
            object? sender,
            EventArgs e)
        {
            if (_isBusy)
                return;

            textBoxDestinationPath.Clear();

            labelStatus.Text = radioEncrypt.Checked
                ? "Выбран режим шифрования"
                : "Выбран режим расшифрования";
        }

        // =====================================================
        // ПОЛУЧЕНИЕ ПАРОЛЯ
        // =====================================================

        private string GetPassword()
        {
            if (radioPasswordKeyboard.Checked)
            {
                return textBoxPassword.Text;
            }

            string path = textBoxPasswordFile.Text;

            if (string.IsNullOrWhiteSpace(path) ||
                !File.Exists(path))
            {
                throw new InvalidOperationException(
                    "Выберите файл с паролем.");
            }

            // Файл должен содержать пароль в UTF-8.
            // Разрешается одна завершающая пустая строка.
            string password = File.ReadAllText(
                path,
                Encoding.UTF8);

            if (password.EndsWith("\r\n"))
            {
                password = password[..^2];
            }
            else if (password.EndsWith("\n") ||
                     password.EndsWith("\r"))
            {
                password = password[..^1];
            }

            return password;
        }

        // =====================================================
        // ЗАПУСК ШИФРОВАНИЯ ИЛИ РАСШИФРОВАНИЯ
        // =====================================================

        private async void buttonExecute_Click(
            object? sender,
            EventArgs e)
        {
            if (_isBusy)
                return;

            string sourcePath = textBoxSourcePath.Text;
            string destinationPath = textBoxDestinationPath.Text;

            if (string.IsNullOrWhiteSpace(sourcePath) ||
                string.IsNullOrWhiteSpace(destinationPath))
            {
                MessageBox.Show(
                    "Необходимо выбрать исходный файл " +
                    "и файл назначения.",
                    "Внимание",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            string password;

            try
            {
                password = GetPassword();

                if (string.IsNullOrEmpty(password))
                {
                    MessageBox.Show(
                        "Пароль не может быть пустым.");

                    return;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Ошибка получения пароля",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            // Проверяем, что входной и выходной файлы различны.
            if (string.Equals(
                Path.GetFullPath(sourcePath),
                Path.GetFullPath(destinationPath),
                StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show(
                    "Исходный файл и файл назначения " +
                    "не должны совпадать.");

                return;
            }

            _isBusy = true;

            SetBusy(true);

            progressBar.Value = 0;

            labelStatus.Text = radioEncrypt.Checked
                ? "Выполняется шифрование..."
                : "Выполняется расшифрование...";

            try
            {
                // Отображение прогресса в интерфейсе.
                var progress = new Progress<int>(
                    value =>
                    {
                        progressBar.Value =
                            Math.Clamp(value, 0, 100);
                    });

                bool encrypt = radioEncrypt.Checked;

                await Task.Run(() =>
                {
                    if (encrypt)
                    {
                        _cipher.EncryptFile(
                            sourcePath,
                            destinationPath,
                            password,
                            progress);
                    }
                    else
                    {
                        _cipher.DecryptFile(
                            sourcePath,
                            destinationPath,
                            password,
                            progress);
                    }
                });

                labelStatus.Text = encrypt
                    ? "Шифрование завершено"
                    : "Расшифрование завершено";

                progressBar.Value = 100;

                MessageBox.Show(
                    encrypt
                        ? "Файл успешно зашифрован."
                        : "Файл успешно расшифрован.",
                    "Готово",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                labelStatus.Text = "Операция завершилась ошибкой";

                MessageBox.Show(
                    "Не удалось выполнить операцию:\n\n" +
                    ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                _isBusy = false;
                SetBusy(false);
            }
        }

        // Включение и отключение элементов во время операции.
        private void SetBusy(bool busy)
        {
            buttonExecute.Enabled = !busy;
            buttonSelectSource.Enabled = !busy;
            buttonSelectDestination.Enabled = !busy;
            buttonSelectPasswordFile.Enabled = !busy;
            buttonTestDes.Enabled = !busy;

            radioEncrypt.Enabled = !busy;
            radioDecrypt.Enabled = !busy;

            radioPasswordKeyboard.Enabled = !busy;
            radioPasswordFile.Enabled = !busy;

            textBoxPassword.Enabled =
                !busy && radioPasswordKeyboard.Checked;

            textBoxPasswordFile.Enabled =
                !busy && radioPasswordFile.Checked;
        }

        // =====================================================
        // ПРОВЕРКА DES НА ИЗВЕСТНОМ ТЕСТОВОМ ВЕКТОРЕ
        // =====================================================

        private void buttonTestDes_Click(
            object? sender,
            EventArgs e)
        {
            try
            {
                // Стандартный тестовый ключ.
                byte[] key =
                    Convert.FromHexString("133457799BBCDFF1");

                // Известный исходный блок.
                byte[] plaintext =
                    Convert.FromHexString("0123456789ABCDEF");

                // Ожидаемый результат.
                string expected =
                    "85E813540F0AB405";

                DesCore des = new DesCore(key);

                byte[] encrypted =
                    des.EncryptBlock(plaintext);

                string actual =
                    Convert.ToHexString(encrypted);

                // Дополнительно проверяем расшифрование.
                byte[] decrypted =
                    des.DecryptBlock(encrypted);

                bool encryptionCorrect =
                    actual == expected;

                bool decryptionCorrect =
                    decrypted.AsSpan().SequenceEqual(plaintext);

                MessageBox.Show(
                    "Контрольная проверка DES\n\n" +
                    $"Исходный блок: {Convert.ToHexString(plaintext)}\n\n" +
                    $"Ожидаемый результат: {expected}\n\n" +
                    $"Полученный результат: {actual}\n\n" +
                    $"Шифрование: {(encryptionCorrect ? "УСПЕШНО" : "ОШИБКА")}\n" +
                    $"Расшифрование: {(decryptionCorrect ? "УСПЕШНО" : "ОШИБКА")}",
                    "Проверка алгоритма",
                    MessageBoxButtons.OK,
                    encryptionCorrect && decryptionCorrect
                        ? MessageBoxIcon.Information
                        : MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка проверки DES:\n" + ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // =====================================================
        // СПРАВКА И ВЫХОД
        // =====================================================

        private void menuAbout_Click(
            object? sender,
            EventArgs e)
        {
            using FormAbout about = new FormAbout();

            about.ShowDialog(this);
        }

        private void menuExit_Click(
            object? sender,
            EventArgs e)
        {
            Close();
        }
    }
}
