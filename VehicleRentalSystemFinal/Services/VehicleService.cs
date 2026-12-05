
using System;
using System.Collections.Generic;
using System.Linq;
using VehicleRentalSystemFinal.Data;
using VehicleRentalSystemFinal.Models;

namespace VehicleRentalSystemFinal.Services
{
    public class VehicleService
    {
        // CREATE
        public void AddVehicle(Vehicle vehicle)
        {
            using (var db = new ApplicationDbContext())
            {
                db.Vehicles.Add(vehicle);
                db.SaveChanges();
            }
        }

        // READ ALL - Using List
        public List<Vehicle> GetAllVehicles()
        {
            using (var db = new ApplicationDbContext())
            {
                return db.Vehicles.ToList();
            }
        }

        // READ BY ID - Using Dictionary
        public Dictionary<int, Vehicle> GetVehicleDictionary()
        {
            using (var db = new ApplicationDbContext())
            {
                return db.Vehicles.ToList()
                    .ToDictionary(v => v.VehicleId);
            }
        }

        // SEARCH - Linear Search
        public List<Vehicle> SearchVehicle(string keyword)
        {
            var vehicles = GetAllVehicles();

            return vehicles.Where(v =>
                v.Brand.IndexOf(
                    keyword,
                    StringComparison.OrdinalIgnoreCase) >= 0
            ).ToList();
        }

        // SORT - Using LINQ
        public List<Vehicle> SortVehiclesByName()
        {
            var vehicles = GetAllVehicles();

            return vehicles.OrderBy(v => v.Brand).ToList();
        }

        // UPDATE
        public void UpdateVehicle(Vehicle vehicle)
        {
            using (var db = new ApplicationDbContext())
            {
                var existing = db.Vehicles.Find(vehicle.VehicleId);

                if (existing == null)
                    throw new Exception("Vehicle not found.");

                db.Entry(existing).CurrentValues.SetValues(vehicle);

                db.SaveChanges();
            }
        }

        // DELETE
        public void DeleteVehicle(int id)
        {
            using (var db = new ApplicationDbContext())
            {
                var vehicle = db.Vehicles.Find(id);

                if (vehicle == null)
                    throw new Exception("Vehicle not found.");

                db.Vehicles.Remove(vehicle);
                db.SaveChanges();
            }
        }

        // Search - Binary Search Algorithm

        public Vehicle BinarySearchVehicle(int vehicleId)
        {
            var vehicles = GetAllVehicles()
                .OrderBy(v => v.VehicleId)
                .ToList();

            int left = 0;
            int right = vehicles.Count - 1;

            while (left <= right)
            {
                int mid = left + (right - left) / 2;

                if (vehicles[mid].VehicleId == vehicleId)
                    return vehicles[mid];

                if (vehicles[mid].VehicleId < vehicleId)
                    left = mid + 1;
                else
                    right = mid - 1;
            }

            return null;
        }

    }
}
