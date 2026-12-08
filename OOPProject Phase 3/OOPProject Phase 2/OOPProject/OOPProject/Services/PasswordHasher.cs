using System;
using System.Security.Cryptography;
using System.Text;

namespace OOPProject.Services
{
    // sha256 hash so no real passwords in files
    public static class PasswordHasher
    {
        public static string Hash(string signInName, string password)
        {
            // mix in sign in name so same passwords hash different
            string salted = signInName.Trim().ToLowerInvariant() + ":" + password;

            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(salted));

                // bytes to hex
                StringBuilder hex = new StringBuilder(bytes.Length * 2);
                foreach (byte b in bytes)
                {
                    hex.Append(b.ToString("x2"));
                }
                return hex.ToString();
            }
        }

        public static bool Verify(string signInName, string password, string storedHash)
        {
            return string.Equals(Hash(signInName, password), storedHash, StringComparison.Ordinal);
        }
    }
}
