using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Models
{
    [Table("patient")]
    public class Patient
    {
        [Column("id")]
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }
        [Column("first_name")]
        public string FirstName { get; set; }
        [Column("last_name")]
        public string LastName { get; set; }
        [Column("oib")]
        [MaxLength(11)]
        [MinLength(11)]
        public string Oib { get; set; }
        [Column("date_of_birth")]
        public DateTime DateOfBirth { get; set; }
        [Column("sex")]
        public char Sex { get; set; }
        public virtual ICollection<CheckUp> CheckUps { get; set; }
        public virtual ICollection<Prescription> Prescriptions { get; set; }
        public virtual MedicalHistory MedicalHistory { get; set; }
        [Column("medical_history_id")]
        public long MedicalHistoryId { get; set; }
    }
}
