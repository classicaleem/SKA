using System.ComponentModel.DataAnnotations;

namespace SKA.Models
{
    public class Shop
    {
        public int ShopId { get; set; }

        [Required]
        [StringLength(100)]
        public string ShopName { get; set; }

        [Required]
        [StringLength(100)]
        public string OwnerName { get; set; }

        [Required]
        [StringLength(200)]
        public string Address { get; set; }

        [Required]
        public string City { get; set; }

        [Required]
        [Phone]
        public string Phone { get; set; }

        [EmailAddress]
        public string Email { get; set; }

        public decimal CreditLimit { get; set; }
        public decimal CurrentBalance { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public int? SalesmanId { get; set; }

        // Navigation properties
        public User Salesman { get; set; }
        public decimal AvailableCredit => CreditLimit - CurrentBalance;
    }
}
