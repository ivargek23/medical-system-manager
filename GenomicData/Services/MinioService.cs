
using Minio;
using Minio.ApiEndpoints;
using Minio.DataModel.Args;

namespace GenomicData.Services
{
    public class MinioService : IMinioService
    {
        private readonly IMinioClient _minioClient;
        private const string BUCKET_NAME = "genes-bucket";
        public MinioService()
        {
            _minioClient = new MinioClient()
                .WithCredentials("eMv0eVKl70IE1kWxWxpV", "QBI1mdKbcFWlUa3dnM1EOmEjLLBO43yOjukcuoDf")
                .WithEndpoint("localhost:9000")
                .Build();
        }
        public async Task<MinioObjectResponse> GetObject(string objectId)
        {
            MemoryStream memoryStream = new();

            var objectResponse = await _minioClient.GetObjectAsync(
                new GetObjectArgs()
                    .WithBucket(BUCKET_NAME)
                    .WithObject(objectId)
                    .WithCallbackStream(stream =>
                    {
                        stream.CopyTo(memoryStream);
                    })
                );

            memoryStream.Position = 0; // reset stream position after copy

            return new()
            {
                Data = memoryStream,
                ContentType = objectResponse.ContentType
            };
        }

        public async Task<string> PutObject(Stream data, string fileName, string contentType, long size)
        {
            string objectId = $"{Guid.NewGuid().ToString()}_{fileName}";

            await _minioClient.PutObjectAsync(
                new PutObjectArgs()
                    .WithBucket(BUCKET_NAME)
                    .WithObjectSize(size)
                    .WithContentType(contentType)
                    .WithObject(objectId)
                    .WithStreamData(data)
                );

            return objectId;
        }

        public async Task<List<string>> GetListOfObjectIds()
        {
            var objectIds = new List<string>();

            try
            {
                var objectArgs = new ListObjectsArgs()
                    .WithBucket(BUCKET_NAME)
                    .WithRecursive(true);

                var observable = _minioClient.ListObjectsEnumAsync(objectArgs);

                await foreach (var ob in observable)
                {
                    objectIds.Add(ob.Key);
                }
            }
            catch (Exception)
            {

                throw;
            }

            return objectIds;
        }

        public async Task DeleteObject(string objectId)
        {
            try
            {
                await _minioClient.RemoveObjectAsync(
                    new RemoveObjectArgs()
                        .WithBucket(BUCKET_NAME)
                        .WithObject(objectId)
                );

                Console.WriteLine($"Deleted object: {objectId} from bucket: {BUCKET_NAME}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting object from MinIO: {ex.Message}");
                throw;
            }
        }
    }
}
