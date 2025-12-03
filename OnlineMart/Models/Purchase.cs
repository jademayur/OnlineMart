using System.ComponentModel.DataAnnotations;

namespace OnlineMart.Models
{
    public class Purchase
    {
        [Key]
        public int Id { get; set; }

        public DateTime PurchaseDate { get; set; } = DateTime.Now;

        // Total amount calculated from items
        public decimal TotalAmount { get; set; }

        // Navigation property
        public ICollection<PurchaseItem> PurchaseItems { get; set; }
    }
}
