using BL.BLModels;
using System.ComponentModel.DataAnnotations;

namespace DoctorPlatform.ViewModels
{
    public class PatientVM
    {
        public long Id { get; set; }
        [Required]
        [Display(Name = "First name")]
        public string FirstName { get; set; }
        [Required]
        [Display(Name = "Last name")]
        public string LastName { get; set; }
        [Required]
        [StringLength(11)]
        [Display(Name = "OIB")]
        public string Oib { get; set; }
        [Required]
        [Display(Name = "Date of birth")]
        public DateTime DateOfBirth { get; set; }
        [Required]
        [Display(Name = "Sex")]
        [RegularExpression("M|F|O")]
        public char Sex { get; set; }
        [Display(Name = "Check ups")]
        public List<CheckUpVM> CheckUps { get; set; } = new List<CheckUpVM>();
        public List<PrescriptionVM> Prescriptions { get; set; } = new List<PrescriptionVM>();
        [Display(Name= "Medical history")]
        public MedicalHistoryVM? MedicalHistory { get; set; }
        public long MedicalHistoryId { get; set; }
    }
}
