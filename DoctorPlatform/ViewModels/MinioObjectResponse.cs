namespace MinioWebExample.Services.Interfaces
{
    public class MinioObjectResponse
    {
        public string ContentType { get; set; }
        public Stream Data { get; set; }
        public string Name { get; set; }
    }
}
