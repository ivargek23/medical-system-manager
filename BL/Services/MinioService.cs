using BL.IServices;
using Microsoft.Extensions.Configuration;
using Minio;
using Minio.DataModel.Args;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Services
{
    public class MinioService : IMinioService
    {
        private readonly IMinioClient _minioClient;
        //string endpoint = "localhost:9000";
        //string accessKey = "eMv0eVKl70IE1kWxWxpV";
        //string secretKey = "QBI1mdKbcFWlUa3dnM1EOmEjLLBO43yOjukcuoDf";
        private const string BUCKET_NAME = "files-bucket";

        public MinioService(IConfiguration configuration)
        {
            string endpoint = "localhost:9000";
            string accessKey = "eMv0eVKl70IE1kWxWxpV";
            string secretKey = "QBI1mdKbcFWlUa3dnM1EOmEjLLBO43yOjukcuoDf";

            _minioClient = new MinioClient()
                .WithCredentials(accessKey, secretKey)
                .WithEndpoint(endpoint)
                .Build();

            EnsureBucketExists().Wait();
        }

        private async Task EnsureBucketExists()
        {
            try
            {
                var found = await _minioClient.BucketExistsAsync(
                    new BucketExistsArgs()
                        .WithBucket(BUCKET_NAME)
                    );

                if (!found)
                {
                    await _minioClient.MakeBucketAsync(
                        new MakeBucketArgs()
                            .WithBucket(BUCKET_NAME)
                        );
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error while checking bucket.");
            }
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

            memoryStream.Position = 0;

            return new()
            {
                Data = memoryStream,
                ContentType = objectResponse.ContentType,
                Name = objectResponse.ObjectName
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
    }
}
