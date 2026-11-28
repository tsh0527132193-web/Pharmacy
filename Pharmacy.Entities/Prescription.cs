using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Pharmacy.Entities
{
    public class Prescription
    {
        [Key]
        public int PrescriptionId { get; set; }

        public DateTime PrescriptionDate { get; set; }

        [ForeignKey("Customer")]
        [MaxLength(9)]
        public string CustomerId { get; set; } = string.Empty;
        public virtual Customer Customer { get; set; } = null!;

        [ForeignKey("Doctor")]
        public int DoctorId { get; set; }
        public virtual Doctor Doctor { get; set; } = null!;
    }
}