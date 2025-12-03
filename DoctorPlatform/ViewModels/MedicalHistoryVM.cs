using BL.BLModels;

namespace DoctorPlatform.ViewModels
{
    public class MedicalHistoryVM
    {
        public long Id { get; set; }
        public long PatientId { get; set; }
        public PatientVM? Patient { get; set; }
        public virtual ICollection<IllnessVM> Illnesses { get; set; } = new List<IllnessVM>();
        public long IllnessId { get; set; }
    }
}
