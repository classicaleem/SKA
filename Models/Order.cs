using System.ComponentModel.DataAnnotations;

namespace SKA.Models
{
    public class Order
    {
        public int OrderId { get; set; }
        public int ShopId { get; set; }
        public DateTime OrderDate { get; set; } = DateTime.Now;

        [Required]
        [DataType(DataType.Date)]
        public DateTime DeliveryDate { get; set; }

        public decimal TotalAmount { get; set; }
        public string Status { get; set; } = "Pending"; // Pending, Confirmed, Delivered, Cancelled
        public int CreatedBy { get; set; }
        public string Remarks { get; set; }

        // Navigation properties
        public Shop Shop { get; set; }
        public User CreatedByUser { get; set; }
        public List<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();
    }

    public class OrderDetail
    {
        public int OrderDetailId { get; set; }
        public int OrderId { get; set; }
        public int ProductId { get; set; }

        [Required]
        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }

        [Required]
        [Range(0.01, double.MaxValue)]
        public decimal UnitPrice { get; set; }

        public decimal TotalPrice => Quantity * UnitPrice;

        // Navigation properties
        public Order Order { get; set; }
        public Product Product { get; set; }
    }
}