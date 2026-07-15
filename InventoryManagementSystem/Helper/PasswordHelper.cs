using System.Security.Cryptography;
using System.Text;

namespace InventoryManagementSystem.Helpers
{
    public static class PasswordHelper
    {

        public static string HashPassword(string password)
        {

            using (SHA256 sha256 = SHA256.Create())
            {

                byte[] bytes =
                    Encoding.UTF8.GetBytes(password);


                byte[] hash =
                    sha256.ComputeHash(bytes);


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



    }
}