using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Models
{
    [Table("examination_file")]
    public class CheckUpFile
    {
        [Column("id")]
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }
        [Column("file_name")]
        [MaxLength(255)]
        public string FileName { get; set; }
        [Column("file_path")]
        [MaxLength(255)]
        public string FilePath { get; set; }
        [Column("file_type")]
        [MaxLength(50)]
        public string FileType { get; set; }
        public virtual CheckUp CheckUp { get; set; }
        [Column("check_up_id")]
        public long CheckUpId { get; set; }
    }
}
