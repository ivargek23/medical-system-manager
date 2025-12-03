namespace DoctorPlatform.ViewModels
{
    public class IllnessVM
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public long MedicalHistoryId { get; set; }
        public MedicalHistoryVM MedicalHistory { get; set; }
    }
}