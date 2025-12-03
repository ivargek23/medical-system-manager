namespace BL.BLModels
{
    public class BLCheckUpType
    {
        public long Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public List<BLCheckUp> CheckUps { get; set; } = new List<BLCheckUp>();
    }
}