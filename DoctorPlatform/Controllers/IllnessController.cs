using AutoMapper;
using BL.IServices;
using DoctorPlatform.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DoctorPlatform.Controllers
{
    [Authorize]
    public class IllnessController : Controller
    {
        private readonly IIllnessService _illnessService;
        private readonly IMedicalHistoryService _medicalHistoryService;
        private readonly IMapper _mapper;
        public IllnessController(IMapper mapper, IIllnessService illnessService, IMedicalHistoryService medhistService)
        {
            _mapper = mapper;
            _illnessService = illnessService;
            _medicalHistoryService = medhistService;
        }
        public IActionResult Index()
        {
            return View();
        }
        [HttpGet]
        public IActionResult Create(long medicalHistoryId)
        {
            var illnessVM = new IllnessVM
            {
                MedicalHistoryId = medicalHistoryId
            };
            return View(illnessVM);
        }
        [HttpPost]
        public IActionResult Create(long medicalHistoryId, IllnessVM illnessVM)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            illnessVM.MedicalHistoryId = medicalHistoryId;
            var illness = _mapper.Map<BL.BLModels.BLIllness>(illnessVM);
            illness.MedicalHistoryId = medicalHistoryId;
            var result = _illnessService.CreateIllness(illness);
            var medhist = _medicalHistoryService.GetMedicalHistoryById((int)medicalHistoryId);
            return RedirectToAction("Details", "Patient", new { id = medhist.PatientId});
        }
    }
}
