using System;
using System.Collections.Generic;
using System.Text;

using System.Security.Cryptography;
using VinylStore.Core.Interfaces;

namespace VinylStore.Services.Services
{
    public class PasswordService : IPasswordService
    {
        private const int Iterations = 210000;
        private const int SaltSize = 16;
        private const int KeySize = 32;

        public string Hash(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
                throw new ArgumentException(
                    "La contraseña no puede estar vacía.");

            byte[] salt =
                RandomNumberGenerator.GetBytes(SaltSize);

            byte[] key = Rfc2898DeriveBytes.Pbkdf2(
                password,
                salt,
                Iterations,
                HashAlgorithmName.SHA256,
                KeySize);

            return string.Join(".",
                Iterations,
                Convert.ToBase64String(salt),
                Convert.ToBase64String(key));
        }

        public bool Verify(
            string storedHash,
            string password)
        {
            if (string.IsNullOrEmpty(storedHash)
                || password == null)
                return false;

            try
            {
                string[] parts = storedHash.Split('.');

                if (parts.Length != 3 ||
                    !int.TryParse(parts[0], out int iterations) ||
                    iterations < 100000 ||
                    iterations > 1000000)
                    return false;

                byte[] salt =
                    Convert.FromBase64String(parts[1]);

                byte[] expectedKey =
                    Convert.FromBase64String(parts[2]);

                if (salt.Length != SaltSize ||
                    expectedKey.Length != KeySize)
                    return false;

                byte[] actualKey =
                    Rfc2898DeriveBytes.Pbkdf2(
                        password,
                        salt,
                        iterations,
                        HashAlgorithmName.SHA256,
                        expectedKey.Length);

                return CryptographicOperations.FixedTimeEquals(
                    actualKey,
                    expectedKey);
            }
            catch (FormatException)
            {
                return false;
            }
        }
    }
}
