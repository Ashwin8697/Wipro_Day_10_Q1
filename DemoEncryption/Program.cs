using System;
using System.Text;
using System.Security.Cryptography;

namespace PasswordHashDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter your password: ");

            string password = Console.ReadLine();

            string hashedPassword = HashPassword(password);

            Console.WriteLine("Hashed Password:");
            Console.WriteLine(hashedPassword);
        }

        public static string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] passwordBytes = Encoding.UTF8.GetBytes(password);

                byte[] hashBytes = sha256.ComputeHash(passwordBytes);

                string hashString = Convert.ToBase64String(hashBytes);

                return hashString;
            }
        }
    }
}