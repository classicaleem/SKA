using System.ComponentModel.DataAnnotations;

namespace SKA.Models
{
    public class Payment
    {
        public int PaymentId { get; set; }
        public int ShopId { get; set; }
        public int? OrderId { get; set; }

        [Required]
        [Range(0.01, double.MaxValue)]
        public decimal Amount { get; set; }

        public DateTime PaymentDate { get; set; } = DateTime.Now;
        public string PaymentType { get; set; } = "Cash"; // Cash, UPI, Bank Transfer, Cheque
        public string ReferenceNumber { get; set; }
        public int CreatedBy { get; set; }
        public string Remarks { get; set; }

        // Navigation properties
        public Shop Shop { get; set; }
        public Order Order { get; set; }
        public User CreatedByUser { get; set; }
    }
}