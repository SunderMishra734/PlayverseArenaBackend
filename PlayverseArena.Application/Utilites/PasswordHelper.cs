using System.Security.Cryptography;
using System.Text;

namespace PlayverseArena.Application.Utilites
{
    public class PasswordHelper
    {
        /// <summary>
        /// Hashes a plain text password using SHA256.
        /// </summary>
        /// <param name="password">The plain text password.</param>
        /// <returns>The hashed password as a hexadecimal string.</returns>
        public static string HashPassword(string password)
        {
            if (string.IsNullOrEmpty(password))
                throw new ArgumentNullException(nameof(password), "Password cannot be null or empty.");

            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] passwordBytes = Encoding.UTF8.GetBytes(password);
                byte[] hashedBytes = sha256.ComputeHash(passwordBytes);
                return ConvertToHex(hashedBytes);
            }
        }

        /// <summary>
        /// Verifies if a plain text password matches a hashed password.
        /// </summary>
        /// <param name="plainPassword">The plain text password.</param>
        /// <param name="hashedPassword">The hashed password to compare with.</param>
        /// <returns>True if the passwords match; otherwise, false.</returns>
        public static bool VerifyPassword(string plainPassword, string hashedPassword)
        {
            if (string.IsNullOrEmpty(plainPassword))
                throw new ArgumentNullException(nameof(plainPassword), "Password cannot be null or empty.");
            if (string.IsNullOrEmpty(hashedPassword))
                throw new ArgumentNullException(nameof(hashedPassword), "Hashed password cannot be null or empty.");

            string hashOfInput = HashPassword(plainPassword);
            return hashOfInput == hashedPassword;
        }

        /// <summary>
        /// Converts a byte array to a hexadecimal string.
        /// </summary>
        /// <param name="bytes">The byte array to convert.</param>
        /// <returns>A hexadecimal string representation of the byte array.</returns>
        private static string ConvertToHex(byte[] bytes)
        {
            StringBuilder sb = new StringBuilder();
            foreach (byte b in bytes)
            {
                sb.Append(b.ToString("x2"));
            }
            return sb.ToString();
        }
    }
}
