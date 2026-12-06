
using System;
using System.Collections.Generic;
using System.Linq;
using VehicleRentalSystemFinal.Data;
using VehicleRentalSystemFinal.Models;

namespace VehicleRentalSystemFinal.Services
{
    public class RentalService
    {
        // QUEUE - Pending Rental Requests
        private static Queue<Rental> pendingRentals =
            new Queue<Rental>();
        // CREATE
        public void AddRental(Rental rental)
        {
            using (var db = new ApplicationDbContext())
            {
                // Generate Rental Code
                var lastRental = db.Rentals
                    .OrderByDescending(r => r.RentalId)
                    .FirstOrDefault();

                int nextNumber = lastRental == null
                    ? 1
                    : lastRental.RentalId + 1;

                rental.RentalCode = "RT" + nextNumber.ToString("D2");

                db.Rentals.Add(rental);
                db.SaveChanges();
            }

            // Add pending rental to Queue
            if (rental.Status == "Pending")
            {
                pendingRentals.Enqueue(rental);
            }
        }

        // READ ALL - List
        public List<Rental> GetAllRentals()
        {
            using (var db = new ApplicationDbContext())
            {
                return db.Rentals.ToList();
            }
        }

        // READ BY ID - Dictionary
        public Rental GetRentalById(int id)
        {
            using (var db = new ApplicationDbContext())
            {
                Dictionary<int, Rental> rentals =
                    db.Rentals.ToList()
                    .ToDictionary(r => r.RentalId);

                return rentals.ContainsKey(id)
                    ? rentals[id]
                    : null;
            }
        }

        // SEARCH - Linear Search
        public List<Rental> SearchRental(string status)
        {
            var rentals = GetAllRentals();

            return rentals.Where(r =>
                !string.IsNullOrEmpty(r.Status) &&
                r.Status.IndexOf(
                    status ?? "",
                    StringComparison.OrdinalIgnoreCase) >= 0
            ).ToList();
        }

        // SORT - By Rental Date
        public List<Rental> SortRentalsByDate()
        {
            return GetAllRentals()
                .OrderBy(r => r.RentalDate)
                .ToList();
        }

        // PROCESS NEXT PENDING RENTAL - Queue FIFO
        public Rental ProcessNextPendingRental()
        {
            if (pendingRentals.Count == 0)
                return null;

            return pendingRentals.Dequeue();
        }

        // UPDATE
        public void UpdateRental(Rental rental)
        {
            using (var db = new ApplicationDbContext())
            {
                var existing = db.Rentals.Find(rental.RentalId);

                if (existing == null)
                    throw new Exception("Rental not found.");

                db.Entry(existing).CurrentValues.SetValues(rental);

                db.SaveChanges();
            }
        }

        // DELETE
        public void DeleteRental(int id)
        {
            using (var db = new ApplicationDbContext())
            {
                var rental = db.Rentals.Find(id);

                if (rental == null)
                    throw new Exception("Rental not found.");

                db.Rentals.Remove(rental);
                db.SaveChanges();
            }
        }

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
    }
}
