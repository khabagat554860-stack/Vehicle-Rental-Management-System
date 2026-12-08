using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VehicleRentalSystemFinal.Models
{
    public class Vehicle
    {
        public int VehicleId { get; set; }
        public string VehicleCode { get; set; } // VC01
        public string Brand { get; set; }
        public string Model { get; set; }
        public string PlateNumber { get; set; }
        public decimal DailyRate { get; set; }
        public string Status { get; set; }

        // DISPLAY INFORMATION IN COMBOBOX
        public string DisplayInfo
        {
            get
            {
                return $"{VehicleCode} - {Brand} {Model} (₱{DailyRate:N2}/day)";
            }
        }
    }
}
