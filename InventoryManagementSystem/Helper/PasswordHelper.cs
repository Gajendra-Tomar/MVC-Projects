using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace InventoryManagementSystem.Helpers
{
    public static class PasswordHelper
    {

        public static string HashPassword(string password)
        {

            using (SHA256 sha256 = SHA256.Create())
            {

                byte[] bytes = Encoding.UTF8.GetBytes(password);

                byte[] hash = sha256.ComputeHash(bytes);

                StringBuilder sb = new StringBuilder();

                foreach (byte b in hash)
                {
                    sb.Append(b.ToString("x2"));
                }

                return sb.ToString();

            }

        }


        public static string GeneratePassword(int length = 10)
        {
            const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZabcdefghijkmnopqrstuvwxyz23456789@#$";

            using (var rng = RandomNumberGenerator.Create())
            {
                var bytes = new byte[length];
                rng.GetBytes(bytes);

                char[] password = new char[length];

                for (int i = 0; i < length; i++)
                {
                    password[i] = chars[bytes[i] % chars.Length];
                }

                return new string(password);
            }
        }

        public static bool VerifyPassword(string password, string hashPassword)
        {

            string hash = HashPassword(password);

            return hash == hashPassword;

        }

        public static bool IsValidPassword(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
                return false;

            if (password.Length < 8 || password.Length > 16)
                return false;

            return Regex.IsMatch(password, @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^a-zA-Z0-9]).{8,16}$");
        }

        public static string GetPasswordValidationMessage()
        {
            return "Password must be 8-16 characters and contain at least one uppercase letter, one lowercase letter, one number and one special character.";
        }


    }
}