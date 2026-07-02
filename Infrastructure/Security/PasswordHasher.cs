using System;
using System.Security.Cryptography;
using System.Text;
using LoginRegisterSystem.Application.Common.Interfaces;

namespace LoginRegisterSystem.Infrastructure.Security
{
    public class PasswordHasher : IPasswordHasher
    {
        private const int KeySize = 64; // 512 bits
        private const int Iterations = 350000;
        private static readonly HashAlgorithmName HashAlgorithm = HashAlgorithmName.SHA512;

        public (string Hash, string Salt) HashPassword(string password)
        {
            var salt = RandomNumberGenerator.GetBytes(KeySize);
            var hash = Rfc2898DeriveBytes.Pbkdf2(
                Encoding.UTF8.GetBytes(password),
                salt,
                Iterations,
                HashAlgorithm,
                KeySize);

            return (Convert.ToHexString(hash), Convert.ToHexString(salt));
        }

        public bool VerifyPassword(string password, string hash, string salt)
        {
            try
            {
                var saltBytes = Convert.FromHexString(salt);
                var hashBytes = Convert.FromHexString(hash);

                var testHash = Rfc2898DeriveBytes.Pbkdf2(
                    Encoding.UTF8.GetBytes(password),
                    saltBytes,
                    Iterations,
                    HashAlgorithm,
                    KeySize);

                return CryptographicOperations.FixedTimeEquals(hashBytes, testHash);
            }
            catch
            {
                return false;
            }
        }
    }
}
