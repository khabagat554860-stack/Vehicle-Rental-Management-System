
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
                vehicle.VehicleCode = GenerateVehicleCode(db);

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

            if (string.IsNullOrWhiteSpace(keyword))
                return vehicles;

            return vehicles.Where(v =>
                (v.Brand != null &&
                 v.Brand.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0)
                ||
                (v.PlateNumber != null &&
                 v.PlateNumber.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0)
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

        // SEARCH - Binary Search Algorithm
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

        // SORT - Quick Sort Algorithm (DSA)
        public List<Vehicle> QuickSortVehiclesByName()
        {
            var vehicles = GetAllVehicles();

            QuickSort(vehicles, 0, vehicles.Count - 1);

            return vehicles;
        }

        // Quick Sort Recursive Method
        private void QuickSort(List<Vehicle> vehicles, int low, int high)
        {
            if (low < high)
            {
                int pivotIndex = Partition(vehicles, low, high);

                QuickSort(vehicles, low, pivotIndex - 1);
                QuickSort(vehicles, pivotIndex + 1, high);
            }
        }

        // Partition Method
        private int Partition(List<Vehicle> vehicles, int low, int high)
        {
            string pivot = vehicles[high].Brand ?? "";

            int i = low - 1;

            for (int j = low; j < high; j++)
            {
                string currentBrand = vehicles[j].Brand ?? "";

                if (string.Compare(
                    currentBrand,
                    pivot,
                    StringComparison.OrdinalIgnoreCase) <= 0)
                {
                    i++;

                    // Swap
                    Vehicle temp = vehicles[i];
                    vehicles[i] = vehicles[j];
                    vehicles[j] = temp;
                }
            }

            // Place pivot in correct position
            Vehicle swap = vehicles[i + 1];
            vehicles[i + 1] = vehicles[high];
            vehicles[high] = swap;

            return i + 1;
        }

        private string GenerateVehicleCode(ApplicationDbContext db)
        {
            var lastVehicle = db.Vehicles
                .OrderByDescending(v => v.VehicleId)
                .FirstOrDefault();

            int nextNumber = lastVehicle == null
                ? 1
                : lastVehicle.VehicleId + 1;

            return "VC" + nextNumber.ToString("D2");
        }
    }
}
