namespace GenomicData.Services
{
    public class MinioObjectResponse
    {
        public string ContentType { get; set; }
        public Stream Data { get; set; }
        public long Size { get; set; }
    }
}
