using AutoMapper;
using BL.BLModels;
using BL.IServices;
using DAL.IRepositories;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Services
{
    public class FileService : IFileService
    {
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IMapper _mapper;
        private readonly IMinioService _minioService;
        public FileService(IRepositoryFactory repositoryFactory, IMapper mapper, IMinioService minioService)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;
            _minioService = minioService;
        }

        public async Task GetFile(string objectId)
        {
            var minioObjectResponse = await _minioService.GetObject(objectId);
            var fileResponse = new BLFileResponse()
            {
                ObjectId = objectId,
                Path = "",
                Name = "",
                ContentType = minioObjectResponse.ContentType,
                Size = minioObjectResponse.Data.Length
            };
        }

        public List<BLCheckUpFile> GetFilesByCheckUpId(long checkUpId)
        {
            var checkUp = _repositoryFactory.CheckUp.GetById(c => c.Id == checkUpId);
            var files = checkUp.CheckUpFiles;
            var blFiles = _mapper.Map<List<BLCheckUpFile>>(files);
            return blFiles;
        }

        public BLCheckUpFile SaveToDatabase(BLCheckUpFile file)
        {
            var fileEntity = _mapper.Map<DAL.Models.CheckUpFile>(file);
            _repositoryFactory.CheckUpFile.Add(fileEntity);
            _repositoryFactory.Save();
            file.Id = fileEntity.Id;
            return file;
        }

        public async Task UploadFile(IFormFile file)
        {
            var fileStream = file.OpenReadStream();
            var fileName = file.FileName;
            var fileContentType = file.ContentType;
            var fileSize = file.Length;

            var objectId = await _minioService.PutObject(fileStream, fileName, fileContentType, fileSize);

            var responseFile = new BLFileResponse()
            {
                ObjectId = objectId,
                Path = "/CheckUp/GetFile/",
                Name = fileName,
                ContentType = fileContentType,
                Size = fileSize
            };
        }
    }
}
