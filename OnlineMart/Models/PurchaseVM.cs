using System.ComponentModel.DataAnnotations;

namespace OnlineMart.Models
{
    public class PurchaseItemVM
    {
        [Required]
        public int ProductId { get; set; }

        [Required]
        [Range(0.01, double.MaxValue)]
        public decimal Quantity { get; set; }

        [Required]
        [Range(0.01, double.MaxValue)]
        public decimal PricePerUnit { get; set; }
    }
    public class PurchaseVM
    {
        public List<PurchaseItemVM> Items { get; set; } = new List<PurchaseItemVM>();
    }
}
