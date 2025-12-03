using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.BLModels
{
    public class BLPatient
    {
        public long Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Oib { get; set; }
        public DateTime DateOfBirth { get; set; }
        public char Sex { get; set; }
        public List<BLCheckUp> CheckUps { get; set; } = new List<BLCheckUp>();
        public List<BLPrescription> Prescriptions { get; set; } = new List<BLPrescription>();
        public BLMedicalHistory MedicalHistory { get; set; }
        public long MedicalHistoryId { get; set; }
    }
}
