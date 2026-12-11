using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace DES_CBC_cypher.Services
{
    public static class PasswordKeyDerivation
    {
        // Размер соли в байтах.
        public const int SaltSize = 16;

        // Размер ключа DES.
        public const int KeySize = 8;

        // Количество итераций PBKDF2.
        public const int Iterations = 200000;

        public static byte[] DeriveKey(
            string password,
            byte[] salt)
        {
            if (string.IsNullOrEmpty(password))
            {
                throw new ArgumentException(
                    "Пароль не может быть пустым.");
            }

            if (salt == null || salt.Length != SaltSize)
            {
                throw new ArgumentException(
                    "Некорректная длина соли.");
            }

            byte[] passwordBytes =
                Encoding.UTF8.GetBytes(password);

            try
            {
                // Получаем 8 байт ключа для DES.
                return Rfc2898DeriveBytes.Pbkdf2(
                    passwordBytes,
                    salt,
                    Iterations,
                    HashAlgorithmName.SHA256,
                    KeySize);
            }
            finally
            {
                CryptographicOperations.ZeroMemory(
                    passwordBytes);
            }
        }
    }
}
