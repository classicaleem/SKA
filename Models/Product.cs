using System.ComponentModel.DataAnnotations;

namespace SKA.Models
{
    public class Product
    {
        public int ProductId { get; set; }

        [Required]
        [StringLength(100)]
        public string ProductName { get; set; }

        public int CategoryId { get; set; }

        [Required]
        [Range(0.01, double.MaxValue)]
        public decimal UnitPrice { get; set; }

        [Required]
        public string Unit { get; set; }

        public string Description { get; set; }
        public int ExpiryDays { get; set; } = 3;
        public bool IsActive { get; set; } = true;
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        // Navigation properties
        public ProductCategory Category { get; set; }
    }

    public class ProductCategory
    {
        public int CategoryId { get; set; }

        [Required]
        [StringLength(50)]
        public string CategoryName { get; set; }

        public string Description { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
