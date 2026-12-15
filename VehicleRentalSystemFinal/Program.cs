
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using VehicleRentalSystemFinal.Data;
using VehicleRentalSystemFinal.Models;
using VehicleRentalSystemFinal.Services;

namespace VehicleRentalSystemFinal
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // CREATE DEFAULT ADMIN ACCOUNT
            var loginService = new LoginService();

            using (var db = new ApplicationDbContext())
            {
                string email = "eren@gmail.com";

                bool exists = db.Admins.Any(a => a.Email == email);

                if (!exists)
                {
                    Admin admin = new Admin
                    {
                        Username = "Eren Yeager",
                        Email = email,
                        Password = loginService.HashPassword("Eren123!")
                    };

                    db.Admins.Add(admin);
                    db.SaveChanges();
                }
            }

            // Require authentication before opening the dashboard.
            Application.Run(new LoginForm());
        }
    }
}
