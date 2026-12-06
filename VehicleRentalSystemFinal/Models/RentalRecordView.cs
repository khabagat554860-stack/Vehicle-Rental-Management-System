namespace VehicleRentalSystemFinal.Models
{
    public class RentalRecordView
    {
        public int RentalId { get; set; }
        public string RentalCode { get; set; }
        public string Vehicle { get; set; }
        public string Customer { get; set; }
        public System.DateTime RentalDate { get; set; }
        public System.DateTime ReturnDate { get; set; }
        public int Days { get; set; }
        public decimal TotalAmount { get; set; }
        public string Status { get; set; }
    }
}