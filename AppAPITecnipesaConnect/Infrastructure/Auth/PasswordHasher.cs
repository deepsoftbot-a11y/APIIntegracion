using System;
using System.Security.Cryptography;
using System.Text;

namespace AppAPITecnipesaConnect.Infrastructure.Auth
{
    public static class PasswordHasher
    {
        public static string ComputeSha256Hash(string rawData)
        {
            using (var sha256 = SHA256.Create())
            {
                var bytes = Encoding.UTF8.GetBytes(rawData);
                var hashBytes = sha256.ComputeHash(bytes);
                return BitConverter.ToString(hashBytes).Replace("-", "").ToLowerInvariant();
            }
        }
    }
} 