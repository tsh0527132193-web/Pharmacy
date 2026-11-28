using System.ComponentModel.DataAnnotations;

namespace Pharmacy.Entities
{
    public class Doctor
    {
        [Key]
        public int DoctorId { get; set; }

        [Required]
        [MaxLength(50)]
        public string DoctorName { get; set; } = string.Empty;

        [Required]
        [MaxLength(10)]
        public string LicenseNumber { get; set; } = string.Empty;

        public virtual ICollection<Prescription> Prescriptions { get; set; } = new List<Prescription>();
    }
}