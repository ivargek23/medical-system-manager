using System.ComponentModel.DataAnnotations.Schema;

namespace BL.BLModels
{
    public class BLMedicalHistory
    {
        public long Id { get; set; }
        public long PatientId { get; set; }
        public BLPatient Patient { get; set; }
        public virtual ICollection<BLIllness> Illnesses { get; set; }
    }
}