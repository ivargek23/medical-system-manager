using DAL.Models;
using System.ComponentModel.DataAnnotations;

namespace DoctorPlatform.ViewModels
{
    public class MedicationVM
    {
        public long Id { get; set; }
        [Required(ErrorMessage ="Medication name is required")]
        [StringLength(50)]
        public string Name { get; set; }
        [Required(ErrorMessage = "Description is required")]
        [StringLength(200)]
        public string Description { get; set; }
        [Required(ErrorMessage = "Dosage is required")]
        [StringLength(50)]
        public string Dosage { get; set; }
        [Required(ErrorMessage = "Type of medication is required")]
        [Display(Name = "Type of Medication")]
        public TypeOfMedication TypeOfMedication { get; set; }
        public List<PrescriptionVM> Prescriptions { get; set; }
    }
}
