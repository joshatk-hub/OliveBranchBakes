using OliveBranchBakes.Branches.Mobile.Models;
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace OliveBranchBakes.Branches.Mobile.Services
{
    public class AccountService
    {
        public static List<Customer> customerList = DataStore.LoadCustomers();
        public static Customer CurrentUser { get; set; } = null;
        public static bool Login(string username, string password)
        {
            foreach (Customer customer in customerList)
            {
                if (customer.Email == username)
                {
                    if (VerifyPassword(password, customer.PasswordHash))
                    {
                        CurrentUser = customer;
                        return true;
                    }
                    else
                    {
                        MessageBox.Show("Invalid username or password. Please try again.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return false;
                    }
                }
                else
                {
                    MessageBox.Show("Invalid username or password. Please try again.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            return false;
        }
        public static void LoginAsGuest()
        {
            CurrentUser = new Customer
            {
                Name = "Guest",
            };
        }

        private const int SaltSize = 16;       // 128 bits
        private const int HashSize = 32;       // 256 bits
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

            // Store salt and hash together
            return $"{Convert.ToBase64String(salt)}:{Convert.ToBase64String(hash)}";
        }

        public static bool VerifyPassword(string password, string storedPassword)
        {
            string[] parts = storedPassword.Split(':');

            byte[] salt = Convert.FromBase64String(parts[0]);
            byte[] storedHash = Convert.FromBase64String(parts[1]);

            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
                password,
                salt,
                Iterations,
                HashAlgorithmName.SHA256,
                HashSize
            );

            return CryptographicOperations.FixedTimeEquals(hash, storedHash);
        }
    }
}
