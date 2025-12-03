namespace BL.BLModels
{
    public class BLCheckUp
    {
        public long Id { get; set; }
        public DateTime Date { get; set; }
        public long PatientId { get; set; }
        public BLPatient Patient { get; set; }
        public long CheckUpTypeId { get; set; }
        public BLCheckUpType CheckUpType { get; set; }
        public List<BLCheckUpFile> CheckUpFiles { get; set; } = new List<BLCheckUpFile>();
        public long DoctorId { get; set; }
        public BLDoctor Doctor { get; set; }
    }
}