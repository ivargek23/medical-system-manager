using DAL.Models;
using System.ComponentModel.DataAnnotations;

namespace BL.BLModels
{
    public class BLPrescription
    {
        public long Id { get; set; }
        public DateTime Date { get; set; }
        public string Frequency { get; set; }
        public string Duration { get; set; }
        public long PatientId { get; set; }
        public long MedicationId { get; set; }
        public BLMedication Medication { get; set; }
        public long DoctorId { get; set; }
        [Display(Name = "Doctor")]
        public string? DoctorName { get; set; }
    }
}