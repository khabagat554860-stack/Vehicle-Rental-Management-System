using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VehicleRentalSystemFinal.Models
{
    public class Customer
    {
        public int CustomerId { get; set; } // Internal database ID

        public string CustomerCode { get; set; } // CT01

        public string FullName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string Address { get; set; }
        public string DriverLicense { get; set; }
        public string DisplayInfo
        {
            get
            {
                return $"{CustomerCode} - {FullName}";
            }
        }
    }
}
