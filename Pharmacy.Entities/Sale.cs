using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Pharmacy.Entities
{
    public class Sale
    {
        [Key]
        public int SaleId { get; set; }

        public DateTime SaleDate { get; set; } = DateTime.Now;

        [Precision(10, 2)]
        public decimal TotalAmount { get; set; }

        [ForeignKey("Customer")]
        [MaxLength(9)]
        public string? CustomerId { get; set; }
        public virtual Customer? Customer { get; set; }

        public virtual ICollection<SaleDetail> SaleDetails { get; set; } = new List<SaleDetail>();
    }
}