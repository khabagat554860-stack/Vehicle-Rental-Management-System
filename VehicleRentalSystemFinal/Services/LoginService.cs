
using System;
using System.Linq;
using System.Security.Cryptography;
using VehicleRentalSystemFinal.Data;
using VehicleRentalSystemFinal.Models;

namespace VehicleRentalSystemFinal.Services
{
    public class LoginService
    {
        private const int Iterations = 150000;
        private const int SaltSize = 16;
        private const int HashSize = 32;

        // PASSWORD HASHING - PBKDF2
        public string HashPassword(string password)
        {
            byte[] salt = new byte[SaltSize];

            using (var generator = RandomNumberGenerator.Create())
            {
                generator.GetBytes(salt);
            }

            using (var pbkdf2 = new Rfc2898DeriveBytes(
                password, salt, Iterations))
            {
                byte[] hash = pbkdf2.GetBytes(HashSize);

                return "PBKDF2$" + Iterations + "$"
                    + Convert.ToBase64String(salt) + "$"
                    + Convert.ToBase64String(hash);
            }
        }

        // VERIFY PASSWORD
        public bool VerifyPassword(
            string password,
            string storedHash)
        {
            if (string.IsNullOrEmpty(password) ||
                string.IsNullOrEmpty(storedHash))
                return false;

            try
            {
                string[] parts = storedHash.Split('$');

                if (parts.Length != 4 || parts[0] != "PBKDF2")
                    return false;

                int iterations = int.Parse(parts[1]);

                if (iterations < 100000 || iterations > 1000000)
                    return false;

                byte[] salt = Convert.FromBase64String(parts[2]);
                byte[] originalHash =
                    Convert.FromBase64String(parts[3]);

                if (salt.Length != SaltSize ||
                    originalHash.Length != HashSize)
                    return false;

                using (var pbkdf2 = new Rfc2898DeriveBytes(
                    password, salt, iterations))
                {
                    byte[] newHash = pbkdf2.GetBytes(HashSize);

                    int difference = 0;

                    for (int i = 0; i < HashSize; i++)
                    {
                        difference |= newHash[i] ^ originalHash[i];
                    }

                    return difference == 0;
                }
            }
            catch
            {
                return false;
            }
        }

        // LOGIN
        public Admin Login(string email, string password)
        {
            if (string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrEmpty(password))
                return null;

            using (var db = new ApplicationDbContext())
            {
                string normalizedEmail = email.Trim();

                var admin = db.Admins.FirstOrDefault(a =>
                    a.Email == normalizedEmail);

                if (admin == null)
                    return null;

                if (!VerifyPassword(password, admin.Password))
                    return null;

                // Never expose the stored password hash
                admin.Password = null;

                return admin;
            }
        }

        // CHECK IF ADMIN EXISTS
        public bool AdminExists(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            using (var db = new ApplicationDbContext())
            {
                return db.Admins.Any(a =>
                    a.Email == email.Trim());
            }
        }

        public void ChangePassword(
            int adminId,
            string currentPassword,
            string newPassword)
        {
            if (adminId <= 0)
                throw new ArgumentOutOfRangeException(nameof(adminId));

            if (string.IsNullOrEmpty(currentPassword))
                throw new ArgumentException(
                    "Enter your current password.",
                    nameof(currentPassword));

            if (string.IsNullOrWhiteSpace(newPassword) ||
                newPassword.Length < 8)
                throw new ArgumentException(
                    "The new password must be at least 8 characters long.",
                    nameof(newPassword));

            if (string.Equals(
                currentPassword,
                newPassword,
                StringComparison.Ordinal))
                throw new ArgumentException(
                    "The new password must be different from the current password.",
                    nameof(newPassword));

            using (var db = new ApplicationDbContext())
            {
                var admin = db.Admins.Find(adminId);

                if (admin == null)
                    throw new InvalidOperationException(
                        "The administrator account could not be found.");

                if (!VerifyPassword(currentPassword, admin.Password))
                    throw new InvalidOperationException(
                        "The current password is incorrect.");

                admin.Password = HashPassword(newPassword);
                db.SaveChanges();
            }
        }
    }
}
