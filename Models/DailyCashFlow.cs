using System.ComponentModel.DataAnnotations;

namespace SKA.Models
{
    public class DailyCashFlow
    {
        public int CashFlowId { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime Date { get; set; }

        public int ShopId { get; set; }
        public decimal OpeningBalance { get; set; }
        public decimal TotalSales { get; set; }
        public decimal TotalPayments { get; set; }
        public decimal ClosingBalance { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        // Navigation properties
        public Shop Shop { get; set; }
        public User CreatedByUser { get; set; }
    }
}