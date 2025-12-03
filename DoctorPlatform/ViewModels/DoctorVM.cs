using BL.BLModels;
using System.ComponentModel.DataAnnotations;

namespace DoctorPlatform.ViewModels
{
    public class DoctorVM
    {
        public long Id { get; set; }
        [Required]
        [StringLength(50)]
        public string FirstName { get; set; }
        [Required]
        [StringLength(50)]
        public string LastName { get; set; }
        [Required]
        [StringLength(11)]
        [RegularExpression(@"^\d{11}$")]
        public string Oib { get; set; }
        public string Title { get; set; }
        public string Specialization { get; set; }
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        [Required]
        [StringLength(50)]
        public string Username { get; set; }
        [Required]
        [StringLength(50)]
        [DataType(DataType.Password)]
        public string Password { get; set; }
        public ICollection<BLCheckUp> CheckUps { get; set; } = new List<BLCheckUp>();
        public ICollection<BLPrescription> Prescriptions { get; set; } = new List<BLPrescription>();
    }
}
