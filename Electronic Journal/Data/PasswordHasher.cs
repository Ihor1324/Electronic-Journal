
using System;
using System.Security.Cryptography;

namespace Electronic_Journal.Data
{
    public static class PasswordHasher
    {
        private const int SaltSize = 16;
        private const int HashSize = 32;
        private const int Iterations = 600000;

        public static string HashPassword(string password)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);

            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
                password,
                salt,
                Iterations,
                HashAlgorithmName.SHA256,
                HashSize
            );

            byte[] result = new byte[SaltSize + HashSize];

            Buffer.BlockCopy(salt, 0, result, 0, SaltSize);
            Buffer.BlockCopy(hash, 0, result, SaltSize, HashSize);

            return Convert.ToBase64String(result);
        }

        public static bool VerifyPassword(string password, string storedHash)
        {
            try
            {
                byte[] data = Convert.FromBase64String(storedHash);

                if (data.Length != SaltSize + HashSize)
                    return false;

                byte[] salt = new byte[SaltSize];
                byte[] originalHash = new byte[HashSize];

                Buffer.BlockCopy(data, 0, salt, 0, SaltSize);
                Buffer.BlockCopy(data, SaltSize, originalHash, 0, HashSize);

                byte[] calculatedHash = Rfc2898DeriveBytes.Pbkdf2(
                    password,
                    salt,
                    Iterations,
                    HashAlgorithmName.SHA256,
                    HashSize
                );

                return CryptographicOperations.FixedTimeEquals(
                    originalHash,
                    calculatedHash
                );
            }
            catch (FormatException)
            {
                return false;
            }
        }
    }
}
