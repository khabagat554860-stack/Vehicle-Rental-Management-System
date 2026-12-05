using System.Data.Entity;
using VehicleRentalSystemFinal.Models;

namespace VehicleRentalSystemFinal.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext()
            : base("VehicleRentalDB")
        {
        }

        public DbSet<Admin> Admins { get; set; }
        public DbSet<Vehicle> Vehicles { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Rental> Rentals { get; set; }
        public DbSet<Payment> Payments { get; set; }
    }
}