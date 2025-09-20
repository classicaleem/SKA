namespace SKA.Models
{
    public class Inventory
    {
        public int InventoryId { get; set; }
        public int ProductId { get; set; }
        public int ShopId { get; set; }
        public int CurrentStock { get; set; }
        public int MinimumStock { get; set; } = 5;
        public DateTime LastUpdated { get; set; } = DateTime.Now;

        // Navigation properties
        public Product Product { get; set; }
        public Shop Shop { get; set; }

        public bool IsLowStock => CurrentStock <= MinimumStock;
    }
}
