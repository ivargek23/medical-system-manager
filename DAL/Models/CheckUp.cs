using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Models
{
    [Table("check_up")]
    public class CheckUp
    {
        [Column("id")]
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }
        [Column("date")]
        public DateTime Date { get; set; }
        public Patient Patient { get; set; }
        [Column("patient_id")]
        public long PatientId { get; set; }
        [Column("check_up_type_id")]
        public long CheckUpTypeId { get; set; }
        public virtual CheckUpType CheckUpType { get; set; }
        public virtual ICollection<CheckUpFile> CheckUpFiles { get; set; } = new List<CheckUpFile>();
        [Column("doctor_id")]
        public long DoctorId { get; set; }
        public virtual Doctor Doctor { get; set; }
    }
}
