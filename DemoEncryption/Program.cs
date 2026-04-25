using System;
using System.Text;
using System.Security.Cryptography;

namespace DemoEncryption
{
    class Program
    {
        static void Main(string[] args)
        {
            string password = "Admin@123";

            string hashedPassword = HashPassword(password);

            Console.WriteLine("Original Password: " + password);
            Console.WriteLine("Hashed Password: " + hashedPassword);
        }

        public static string HashPassword(string password)
        {
            // Step 1: Add Salt (extra security)
            string salt = "my_secure_salt";

            string saltedPassword = password + salt;

            // Step 2: Convert to bytes
            byte[] bytes = Encoding.UTF8.GetBytes(saltedPassword);

            // Step 3: Create SHA256 object
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] hash = sha256.ComputeHash(bytes);

                // Step 4: Convert to Base64 string
                return Convert.ToBase64String(hash);
            }
        }
    }
}