using AutoMapper;
using BL.IServices;
using DoctorPlatform.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DoctorPlatform.Controllers
{
    [Authorize]
    public class FileController : Controller
    {
        private readonly IFileService _fileService;
        private readonly IMapper _mapper;
        public FileController(IFileService fileService, IMapper mapper)
        {
            _fileService = fileService;
            _mapper = mapper;
        }
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult UploadFile()
        {
            return View();
        }
        [HttpPost]
        public IActionResult UploadFile(IFormFile file)
        {
            _fileService.UploadFile(file);
            var fileVM = new CheckUpFileVM
            {
                FilePath = file.FileName,
                FileName = file.FileName,
                FileType = file.ContentType,
                CheckUpId = 1
            };
            var blFile = _mapper.Map<BL.BLModels.BLCheckUpFile>(fileVM);
            _fileService.SaveToDatabase(blFile);
            return RedirectToAction("Index");
        }
        public IActionResult GetFile(string objectId)
        {
            _fileService.GetFile(objectId);
            return RedirectToAction("Index");
        }
    }
}
