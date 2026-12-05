
using System;
using System.Collections.Generic;
using System.Linq;
using VehicleRentalSystemFinal.Data;
using VehicleRentalSystemFinal.Models;

namespace VehicleRentalSystemFinal.Services
{
    public class CustomerService
    {
        // CREATE
        public void AddCustomer(Customer customer)
        {
            using (var db = new ApplicationDbContext())
            {
                db.Customers.Add(customer);
                db.SaveChanges();
            }
        }

        // READ ALL - List
        public List<Customer> GetAllCustomers()
        {
            using (var db = new ApplicationDbContext())
            {
                return db.Customers.ToList();
            }
        }

        // READ BY ID - Dictionary
        public Customer GetCustomerById(int id)
        {
            using (var db = new ApplicationDbContext())
            {
                Dictionary<int, Customer> customers =
                    db.Customers.ToList()
                    .ToDictionary(c => c.CustomerId);

                return customers.ContainsKey(id)
                    ? customers[id]
                    : null;
            }
        }

        // SEARCH - Linear Search
        public List<Customer> SearchCustomer(string keyword)
        {
            var customers = GetAllCustomers();

            return customers.Where(c =>
                c.FullName.IndexOf(
                    keyword ?? "",
                    StringComparison.OrdinalIgnoreCase) >= 0
                ||
                c.Email.IndexOf(
                    keyword ?? "",
                    StringComparison.OrdinalIgnoreCase) >= 0
                ||
                c.PhoneNumber.IndexOf(
                    keyword ?? "",
                    StringComparison.OrdinalIgnoreCase) >= 0
            ).ToList();
        }

        // SORT - Alphabetical Order
        public List<Customer> SortCustomersByName()
        {
            return GetAllCustomers()
                .OrderBy(c => c.FullName)
                .ToList();
        }

        // UPDATE
        public void UpdateCustomer(Customer customer)
        {
            using (var db = new ApplicationDbContext())
            {
                var existing = db.Customers.Find(customer.CustomerId);

                if (existing == null)
                    throw new Exception("Customer not found.");

                db.Entry(existing).CurrentValues.SetValues(customer);

                db.SaveChanges();
            }
        }

        // DELETE
        public void DeleteCustomer(int id)
        {
            using (var db = new ApplicationDbContext())
            {
                var customer = db.Customers.Find(id);

                if (customer == null)
                    throw new Exception("Customer not found.");

                db.Customers.Remove(customer);
                db.SaveChanges();
            }
        }
    }
}
