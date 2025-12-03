using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Models
{
    [Table("medical_history")]
    public class MedicalHistory
    {
        [Column("id")]
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }
        [Column("patient_id")]
        public long PatientId { get; set; }
        public virtual Patient Patient { get; set; }
        public virtual ICollection<Illness> Illnesses { get; set; } = new List<Illness>();
    }
}
