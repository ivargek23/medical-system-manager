using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Models
{
    [Table("medication")]
    public class Medication
    {
        [Column("id")]
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }
        [Column("name")]
        public string Name { get; set; }
        [Column("description")]
        public string Description { get; set; }
        [Column("dosage")]
        public string Dosage { get; set; }
        [Column("type_of_medication")]
        public TypeOfMedication TypeOfMedication { get; set; }
        public virtual ICollection<Prescription> Prescriptions { get; set; }
    }
}
