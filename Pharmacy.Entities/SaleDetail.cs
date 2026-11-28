using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

namespace Pharmacy.Entities
{
    public class SaleDetail
    {
        [ForeignKey("Sale")]
        public int SaleId { get; set; }
        public virtual Sale Sale { get; set; } = null!;

        [ForeignKey("Medicine")]
        public int MedicineId { get; set; }
        public virtual Medicine Medicine { get; set; } = null!;

        public int Quantity { get; set; }

        [Precision(10, 2)]
        public decimal UnitPrice { get; set; }
    }
}