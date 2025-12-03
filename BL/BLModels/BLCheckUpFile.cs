namespace BL.BLModels
{
    public class BLCheckUpFile
    {
        public long Id { get; set; }
        public string FileName { get; set; }
        public string FilePath { get; set; }
        public string FileType { get; set; }
        public long CheckUpId { get; set; }
        public BLCheckUp CheckUp { get; set; }
    }
}