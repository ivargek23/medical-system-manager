using BL.BLModels;

namespace DoctorPlatform.ViewModels
{
    public class CheckUpTypeVM
    {
        public long Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public List<CheckUpVM> CheckUps { get; set; } = new List<CheckUpVM>();
    }
}
