using AutoMapper;
using BL.BLModels;
using BL.IServices;
using DAL.Models;
using DoctorPlatform.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace DoctorPlatform.Controllers
{
    [Authorize]
    public class CheckUpController : Controller
    {
        private readonly ICheckUpService _checkUpService;
        private readonly ICheckUpTypeService _checkUpTypeService;
        private readonly IPatientService _patientService;
        private readonly IDoctorService _doctorService;
        private readonly IFileService _fileService;
        private readonly IMinioService _minioService;
        private readonly IMapper _mapper;

        public CheckUpController(ICheckUpService checkUpService, IMapper mapper, ICheckUpTypeService checkUpTypeService, IPatientService patientService, IDoctorService doctorService, IFileService fileService, IMinioService minioService)
        {
            _checkUpService = checkUpService;
            _mapper = mapper;
            _checkUpTypeService = checkUpTypeService;
            _patientService = patientService;
            _doctorService = doctorService;
            _fileService = fileService;
            _minioService = minioService;
        }
        public ActionResult Index()
        {
            var checkUps = _checkUpService.GetAllCheckUps();
            var checkUpVms = _mapper.Map<IEnumerable<CheckUpVM>>(checkUps);

            return View(checkUpVms);
        }

        [HttpGet]
        public ActionResult Create(int patientId)
        {
            var checkUpVm = new CheckUpVM
            {
                PatientId = patientId
            };

            var checkUpTypes = _checkUpTypeService.GetAll().ToList();
            var checkUpTypeVms = _mapper.Map<IEnumerable<CheckUpTypeVM>>(checkUpTypes);
            ViewBag.CheckUpTypes = checkUpTypeVms.Select(c => new SelectListItem
            {
                Value = c.Id.ToString(),
                Text = c.Name
            });

            return View(checkUpVm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int patientId, CheckUpVM checkUpVm)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var checkUpTypes = _checkUpTypeService.GetAll().ToList();
                    var checkUpTypeVms = _mapper.Map<IEnumerable<CheckUpTypeVM>>(checkUpTypes);
                    ViewBag.CheckUpTypes = checkUpTypeVms.Select(c => new SelectListItem
                    {
                        Value = c.Id.ToString(),
                        Text = c.Name
                    });
                    return View(checkUpVm);
                }
                var doctor = _doctorService.GetDoctorByUsername(User.Identity.Name);
                var doctorId = doctor?.Id;
                checkUpVm.DoctorId = doctorId.Value;
                checkUpVm.PatientId = patientId;

                var checkUp = _mapper.Map<BLCheckUp>(checkUpVm);
                _checkUpService.AddCheckUp(checkUp);
                checkUpVm.Id = checkUp.Id;
                var files = Request.Form.Files;
                
                if (files.Count > 0)
                {
                    var file = files[0];
                    var fileStream = file.OpenReadStream();
                    var fileName = file.FileName;
                    var fileContentType = file.ContentType;
                    var fileSize = file.Length;

                    var objectId = _minioService.PutObject(fileStream, fileName, fileContentType, fileSize).Result;
                    var checkUpFileBL = new BLCheckUpFile
                    {
                        FileName = fileName,
                        CheckUpId = checkUp.Id,
                        FilePath = $"CheckUp/GetFile/{objectId}",
                        FileType = fileContentType
                    };
                    _fileService.SaveToDatabase(checkUpFileBL);
                }

                return RedirectToAction("Details", "Patient", new { id = patientId });
            }
            catch
            {
                return View();
            }
        }

        public async Task<IActionResult> GetFile(string objectId)
        {
            var minioFile = await _minioService.GetObject(objectId);

            return File(minioFile.Data, minioFile.ContentType);
        }

        public ActionResult Edit(int id)
        {
            var checkUp = _checkUpService.GetCheckUpById(id);
            var checkUpVm = _mapper.Map<CheckUpVM>(checkUp);

            return View(checkUpVm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, CheckUpVM checkUpVm)
        {
            try
            {
                var checkUp = _mapper.Map<BLCheckUp>(checkUpVm);
                _checkUpService.UpdateCheckUp(id, checkUp);

                var files = Request.Form.Files;
                if (files.Count > 0)
                {
                    var file = files[0];
                    var fileStream = file.OpenReadStream();
                    var fileName = file.FileName;
                    var fileContentType = file.ContentType;
                    var fileSize = file.Length;

                    var objectId = _minioService.PutObject(fileStream, fileName, fileContentType, fileSize).Result;
                    var checkUpFileBL = new BLCheckUpFile
                    {
                        FileName = fileName,
                        CheckUpId = checkUp.Id,
                        FilePath = $"CheckUp/GetFile/{objectId}",
                        FileType = fileContentType
                    };
                    _fileService.SaveToDatabase(checkUpFileBL);
                }

                return RedirectToAction("Details", "Patient", new { id = checkUpVm.PatientId});
            }
            catch
            {
                return View();
            }
        }

        public ActionResult Delete(int id)
        {
            var checkUp = _checkUpService.GetCheckUpById(id);
            var checkUpVm = _mapper.Map<CheckUpVM>(checkUp);

            return View(checkUpVm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, CheckUpVM checkUpVm)
        {
            try
            {
                var deletedCheckUp = _checkUpService.DeleteCheckUp(id);
                if (deletedCheckUp == null)
                {
                    return NotFound($"CheckUp with id {checkUpVm.Id} could not be found.");
                }

                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        public ActionResult Details(int id)
        {
            var checkUp = _checkUpService.GetCheckUpById(id);
            var checkUpVm = _mapper.Map<CheckUpVM>(checkUp);

            var checkUpFiles = _fileService.GetFilesByCheckUpId(id);
            var checkUpFileVms = _mapper.Map<IEnumerable<CheckUpFileVM>>(checkUpFiles);
            checkUpVm.CheckUpFiles = checkUpFileVms.ToList();

            return View(checkUpVm);
        }
        public async Task<IActionResult> Download(string path)
        {
            var objectId = path.Split("/").Last();
            var minioFile = await _minioService.GetObject(objectId);
            return File(minioFile.Data, minioFile.ContentType, minioFile.Name);
        }
    }
}
