using BL.BLModels;
using DAL.Models;
using DoctorPlatform.HelpingClasses;
using System.ComponentModel.DataAnnotations;

namespace DoctorPlatform.ViewModels
{
    public class CheckUpVM
    {
        public long Id { get; set; }
        [Required]
        [DateGreaterThanNow]
        [Display(Name = "Date")]
        public DateTime Date { get; set; }
        [Display(Name = "Patient")]
        public long PatientId { get; set; }
        [Display(Name = "Patient")]
        public PatientVM Patient { get; set; }
        [Display(Name = "Check up type")]
        public long CheckUpTypeId { get; set; }
        [Display(Name = "Check up type")]
        public string? CheckUpTypeName { get; set; }
        public CheckUpTypeVM CheckUpType { get; set; }
        public List<CheckUpFileVM> CheckUpFiles { get; set; } = new List<CheckUpFileVM>();
        public long? DoctorId { get; set; }
        [Display(Name = "Doctor")]
        public DoctorVM? Doctor { get; set; }
    }
}
