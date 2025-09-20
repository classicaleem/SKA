namespace SKA.Models.ViewModels
{
    public class DashboardViewModel
    {
        public int TotalShops { get; set; }
        public int ActiveOrders { get; set; }
        public decimal TodaysSales { get; set; }
        public decimal PendingPayments { get; set; }
        public int LowStockItems { get; set; }
        public List<Shop> RecentShops { get; set; } = new List<Shop>();
        public List<Order> RecentOrders { get; set; } = new List<Order>();
        public List<Inventory> LowStockProducts { get; set; } = new List<Inventory>();
    }

    public class OrderCreateViewModel
    {
        public int ShopId { get; set; }
        public DateTime DeliveryDate { get; set; } = DateTime.Today.AddDays(1);
        public string Remarks { get; set; }
        public List<OrderDetailViewModel> OrderDetails { get; set; } = new List<OrderDetailViewModel>();

        // For dropdown lists
        public List<Shop> Shops { get; set; } = new List<Shop>();
        public List<Product> Products { get; set; } = new List<Product>();
    }

    public class OrderDetailViewModel
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalPrice => Quantity * UnitPrice;
    }

    public class PaymentCreateViewModel
    {
        public int ShopId { get; set; }
        public int? OrderId { get; set; }
        public decimal Amount { get; set; }
        public DateTime PaymentDate { get; set; } = DateTime.Today;
        public string PaymentType { get; set; } = "Cash";
        public string ReferenceNumber { get; set; }
        public string Remarks { get; set; }

        // For dropdown lists
        public List<Shop> Shops { get; set; } = new List<Shop>();
        public List<Order> Orders { get; set; } = new List<Order>();
    }
}