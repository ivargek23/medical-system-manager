using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Models
{
    [Table("doctor")]
    public class Doctor
    {
        [Column("id")]
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }
        [Column("first_name")]
        [Required]
        public string FirstName { get; set; }
        [Column("last_name")]
        [Required]
        public string LastName { get; set; }
        [Column("oib")]
        [MaxLength(11)]
        [MinLength(11)]
        [Required]
        public string Oib { get; set; }
        [Column("title")]
        public string Title { get; set; }
        [Column("specialization")]
        public string Specialization { get; set; }
        [Column("email")]
        [EmailAddress]
        [Required]
        public string Email { get; set; }
        [Column("username")]
        [Required]
        public string Username { get; set; }
        [Column("pwd_hash")]
        public string PwdHash { get; set; }
        [Column("pwd_salt")]
        public string PwdSalt { get; set; }
        public virtual ICollection<CheckUp> CheckUps { get; set; }
        public virtual ICollection<Prescription> Prescriptions { get; set; }
    }
}
