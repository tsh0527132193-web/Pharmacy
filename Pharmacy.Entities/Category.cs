using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Pharmacy.Entities
{
    public class Category
    {
        [Key]
        public int CategoryId { get; set; }

        [Required]
        [MaxLength(50)]
        [Column("Name")]
        public string CategoryName { get; set; } = string.Empty;

        public virtual ICollection<Medicine> Medicines { get; set; } = new List<Medicine>();
    }
}