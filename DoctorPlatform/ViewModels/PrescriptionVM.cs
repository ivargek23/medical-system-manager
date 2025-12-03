using BL.BLModels;
using DAL.Models;
using System.ComponentModel.DataAnnotations;

namespace DoctorPlatform.ViewModels
{
    public class PrescriptionVM
    {
        public long Id { get; set; }
        [Required]
        public DateTime Date { get; set; }
        [MaxLength(255)]
        [Display(Name = "Frequency")]
        [Required]
        public string Frequency { get; set; }
        [MaxLength(255)]
        [Display(Name = "Duration")]
        [Required]
        public string Duration { get; set; }
        [Display(Name = "Patient")]
        public long PatientId { get; set; }
        [Display(Name = "Patient")]
        public string PatientName { get; set; }
        [Display(Name = "Medication")]
        public long MedicationId { get; set; }
        [Display(Name = "Medication")]
        public string MedicationName { get; set; }
        public long DoctorId { get; set; }
        [Display(Name = "Doctor")]
        public string? DoctorName { get; set; }
    }
}
