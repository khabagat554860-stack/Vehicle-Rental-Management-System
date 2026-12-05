
using System;
using System.Collections.Generic;
using System.Linq;
using VehicleRentalSystemFinal.Data;
using VehicleRentalSystemFinal.Models;

namespace VehicleRentalSystemFinal.Services
{
    public class PaymentService
    {
        // STACK - Recent Payment Operations
        private static Stack<string> paymentHistory =
            new Stack<string>();

        // CREATE
        public void AddPayment(Payment payment)
        {
            using (var db = new ApplicationDbContext())
            {
                db.Payments.Add(payment);
                db.SaveChanges();
            }

            paymentHistory.Push(
                "Added Payment ID: " + payment.PaymentId
            );
        }

        // READ ALL - List
        public List<Payment> GetAllPayments()
        {
            using (var db = new ApplicationDbContext())
            {
                return db.Payments.ToList();
            }
        }

        // READ BY ID - Dictionary
        public Payment GetPaymentById(int id)
        {
            using (var db = new ApplicationDbContext())
            {
                Dictionary<int, Payment> payments =
                    db.Payments.ToList()
                    .ToDictionary(p => p.PaymentId);

                return payments.ContainsKey(id)
                    ? payments[id]
                    : null;
            }
        }

        // SEARCH - Linear Search
        public List<Payment> SearchPayment(string keyword)
        {
            var payments = GetAllPayments();

            keyword = keyword ?? "";

            return payments.Where(p =>
                (!string.IsNullOrEmpty(p.PaymentMethod) &&
                 p.PaymentMethod.IndexOf(
                    keyword,
                    StringComparison.OrdinalIgnoreCase) >= 0)
                ||
                (!string.IsNullOrEmpty(p.Status) &&
                 p.Status.IndexOf(
                    keyword,
                    StringComparison.OrdinalIgnoreCase) >= 0)
            ).ToList();
        }

        // SORT - By Payment Date
        public List<Payment> SortPaymentsByDate()
        {
            return GetAllPayments()
                .OrderBy(p => p.PaymentDate)
                .ToList();
        }

        // SORT - By Amount
        public List<Payment> SortPaymentsByAmount()
        {
            return GetAllPayments()
                .OrderByDescending(p => p.Amount)
                .ToList();
        }

        // STACK - Get Recent Payment Operation
        public string GetLastPaymentOperation()
        {
            if (paymentHistory.Count == 0)
                return "No payment history available.";

            return paymentHistory.Peek();
        }

        // STACK - Get All Payment History
        public List<string> GetPaymentHistory()
        {
            return paymentHistory.ToList();
        }

        // UPDATE
        public void UpdatePayment(Payment payment)
        {
            using (var db = new ApplicationDbContext())
            {
                var existing = db.Payments.Find(payment.PaymentId);

                if (existing == null)
                    throw new Exception("Payment not found.");

                db.Entry(existing).CurrentValues.SetValues(payment);

                db.SaveChanges();
            }

            paymentHistory.Push(
                "Updated Payment ID: " + payment.PaymentId
            );
        }

        // DELETE
        public void DeletePayment(int id)
        {
            using (var db = new ApplicationDbContext())
            {
                var payment = db.Payments.Find(id);

                if (payment == null)
                    throw new Exception("Payment not found.");

                db.Payments.Remove(payment);
                db.SaveChanges();
            }

            paymentHistory.Push(
                "Deleted Payment ID: " + id
            );
        }
    }
}
