using BL.BLModels;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.IServices
{
    public interface IFileService
    {
        public Task UploadFile(IFormFile file);
        public Task GetFile(string objectId);
        public BLCheckUpFile SaveToDatabase(BLCheckUpFile file);
        public List<BLCheckUpFile> GetFilesByCheckUpId(long checkUpId);
    }
}
