using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.IServices
{
    public interface IMinioService
    {
        /// <summary>
        /// Uploads given object data to Minio
        /// </summary>
        /// <param name="data">File stream.</param>
        /// <param name="fileName">Name of the file.</param>
        /// <param name="contentType">File content type.</param>
        /// <param name="size">File size in bytes.</param>
        /// <returns></returns>
        /// 
        public Task<string> PutObject(Stream data, string fileName, string contentType, long size);
        /// <summary>
        /// Returns binary stream of data for a given file in a MINIO bucket.
        /// </summary>
        /// <param name="objectId">Object id (unique identifier for bucket)</param>
        /// <returns></returns>
        public Task<MinioObjectResponse> GetObject(string objectId);
    }
}
