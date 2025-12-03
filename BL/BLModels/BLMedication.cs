using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.BLModels
{
    public class BLMedication
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Dosage { get; set; }
        public TypeOfMedication TypeOfMedication { get; set; }
        public ICollection<BLPrescription> Prescriptions { get; set; }
    }
}
