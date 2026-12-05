
using System;
using System.Collections.Generic;
using System.Linq;
using VehicleRentalSystemFinal.Data;
using VehicleRentalSystemFinal.Models;

namespace VehicleRentalSystemFinal.Services
{
    public class AdminService
    {
        // CREATE
        public void AddAdmin(Admin admin)
        {
            using (var db = new ApplicationDbContext())
            {
                bool emailExists = db.Admins.Any(a =>
                    a.Email == admin.Email);

                if (emailExists)
                    throw new Exception("Email already exists.");

                db.Admins.Add(admin);
                db.SaveChanges();
            }
        }

        // READ ALL - List
        public List<Admin> GetAllAdmins()
        {
            using (var db = new ApplicationDbContext())
            {
                return db.Admins.ToList();
            }
        }

        // READ BY ID - Dictionary
        public Admin GetAdminById(int id)
        {
            using (var db = new ApplicationDbContext())
            {
                Dictionary<int, Admin> admins =
                    db.Admins.ToList()
                    .ToDictionary(a => a.AdminId);

                return admins.ContainsKey(id)
                    ? admins[id]
                    : null;
            }
        }

        // SEARCH - Linear Search
        public List<Admin> SearchAdmin(string keyword)
        {
            var admins = GetAllAdmins();

            keyword = keyword ?? "";

            return admins.Where(a =>
                (!string.IsNullOrEmpty(a.Username) &&
                 a.Username.IndexOf(
                    keyword,
                    StringComparison.OrdinalIgnoreCase) >= 0)
                ||
                (!string.IsNullOrEmpty(a.Email) &&
                 a.Email.IndexOf(
                    keyword,
                    StringComparison.OrdinalIgnoreCase) >= 0)
            ).ToList();
        }

        // SORT - Alphabetical Order
        public List<Admin> SortAdminsByName()
        {
            return GetAllAdmins()
                .OrderBy(a => a.Username)
                .ToList();
        }

        // HASHSET - Get Unique Admin Emails
        public HashSet<string> GetUniqueAdminEmails()
        {
            var admins = GetAllAdmins();

            return new HashSet<string>(
                admins
                    .Where(a => !string.IsNullOrWhiteSpace(a.Email))
                    .Select(a => a.Email.Trim()),
                StringComparer.OrdinalIgnoreCase
            );
        }

        // UPDATE
        public void UpdateAdmin(Admin admin)
        {
            using (var db = new ApplicationDbContext())
            {
                var existing = db.Admins.Find(admin.AdminId);

                if (existing == null)
                    throw new Exception("Admin not found.");

                bool emailExists = db.Admins.Any(a =>
                    a.Email == admin.Email &&
                    a.AdminId != admin.AdminId);

                if (emailExists)
                    throw new Exception("Email already exists.");

                db.Entry(existing).CurrentValues.SetValues(admin);

                db.SaveChanges();
            }
        }

        // DELETE
        public void DeleteAdmin(int id)
        {
            using (var db = new ApplicationDbContext())
            {
                var admin = db.Admins.Find(id);

                if (admin == null)
                    throw new Exception("Admin not found.");

                db.Admins.Remove(admin);
                db.SaveChanges();
            }
        }
    }
}
