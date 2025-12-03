using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DAL.Models
{
    [Table("prescription")]
    public class Prescription
    {
        [Column("id")]
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }
        [Column("date")]
        [Required]
        public DateTime Date { get; set; }
        [Column("frequency")]
        [MaxLength(255)]
        public string Frequency { get; set; }
        [Column("duration")]
        [MaxLength(255)]
        public string Duration { get; set; }
        [Column("patient_id")]
        [Required]
        public long PatientId { get; set; }
        public virtual Patient Patient { get; set; }
        [Column("medication_id")]
        [Required]
        public long MedicationId { get; set; }
        public virtual Medication Medication { get; set; }
        [Column("doctor_id")]
        public long DoctorId { get; set; }
        public virtual Doctor Doctor { get; set; }
    }
}