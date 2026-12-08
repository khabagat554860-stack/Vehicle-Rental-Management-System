
using System;
using System.Collections.Generic;
using System.Linq;
using VehicleRentalSystemFinal.Data;
using VehicleRentalSystemFinal.Models;

namespace VehicleRentalSystemFinal.Services
{
    public class RentalService
    {
        // GET AVAILABLE VEHICLES
        public List<Vehicle> GetAvailableVehicles()
        {
            using (var db = new ApplicationDbContext())
            {
                return db.Vehicles
                    .Where(v => v.Status == "Available")
                    .ToList();
            }
        }

        // CREATE RENTAL
        public void AddRental(int vehicleId, int customerId, int days)
        {
            if (days <= 0)
                throw new Exception("Rental duration must be at least 1 day.");

            using (var db = new ApplicationDbContext())
            using (var transaction = db.Database.BeginTransaction())
            {
                var vehicle = db.Vehicles.Find(vehicleId);

                if (vehicle == null)
                    throw new Exception("Vehicle not found.");

                if (vehicle.Status != "Available")
                    throw new Exception("Vehicle is not available.");

                var customer = db.Customers.Find(customerId);

                if (customer == null)
                    throw new Exception("Customer not found.");

                DateTime rentalDate = DateTime.Today;
                DateTime returnDate = rentalDate.AddDays(days);

                Rental rental = new Rental
                {
                    RentalCode = GenerateRentalCode(db),
                    VehicleId = vehicleId,
                    CustomerId = customerId,
                    RentalDate = rentalDate,
                    ReturnDate = returnDate,
                    TotalAmount = vehicle.DailyRate * days,
                    Status = "Active"
                };

                db.Rentals.Add(rental);

                // UPDATE VEHICLE STATUS
                vehicle.Status = "Rented";

                db.SaveChanges();
                transaction.Commit();
            }
        }

        // RETURN VEHICLE
        public void ReturnVehicle(int rentalId)
        {
            using (var db = new ApplicationDbContext())
            using (var transaction = db.Database.BeginTransaction())
            {
                var rental = db.Rentals.Find(rentalId);

                if (rental == null)
                    throw new Exception("Rental not found.");

                if (rental.Status != "Active")
                    throw new Exception("This rental is already returned.");

                var vehicle = db.Vehicles.Find(rental.VehicleId);

                if (vehicle == null)
                    throw new Exception("Vehicle not found.");

                rental.Status = "Returned";
                vehicle.Status = "Available";

                db.SaveChanges();
                transaction.Commit();
            }
        }

        // GET ALL RENTALS
        public List<Rental> GetAllRentals()
        {
            using (var db = new ApplicationDbContext())
            {
                return db.Rentals.ToList();
            }
        }

        // GENERATE RENTAL CODE
        private string GenerateRentalCode(ApplicationDbContext db)
        {
            var lastRental = db.Rentals
                .OrderByDescending(r => r.RentalId)
                .FirstOrDefault();

            int nextNumber = lastRental == null
                ? 1
                : lastRental.RentalId + 1;

            return "RT" + nextNumber.ToString("D2");
        }

        // GET RENTAL RECORDS FOR DATAGRIDVIEW
        public List<RentalRecordView> GetRentalRecords()
        {
            using (var db = new ApplicationDbContext())
            {
                var records = (
                    from r in db.Rentals
                    join v in db.Vehicles
                        on r.VehicleId equals v.VehicleId
                    join c in db.Customers
                        on r.CustomerId equals c.CustomerId
                    select new
                    {
                        r.RentalId,
                        r.RentalCode,

                        Vehicle = v.VehicleCode + " - " +
                                  v.Brand + " " + v.Model,

                        Customer = c.CustomerCode + " - " +
                                   c.FullName,

                        r.RentalDate,
                        r.ReturnDate,
                        r.TotalAmount,
                        r.Status
                    }).ToList();

                return records.Select(r => new RentalRecordView
                {
                    RentalId = r.RentalId,
                    RentalCode = r.RentalCode,
                    Vehicle = r.Vehicle,
                    Customer = r.Customer,
                    RentalDate = r.RentalDate,
                    ReturnDate = r.ReturnDate,
                    Days = (r.ReturnDate - r.RentalDate).Days,
                    TotalAmount = r.TotalAmount,
                    Status = r.Status

                }).ToList();
            }
        }
    }
}
