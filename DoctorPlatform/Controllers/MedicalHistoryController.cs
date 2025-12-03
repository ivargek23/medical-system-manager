using AutoMapper;
using BL.IServices;
using DoctorPlatform.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DoctorPlatform.Controllers
{
    [Authorize]
    public class MedicalHistoryController : Controller
    {
        private readonly IMedicalHistoryService _medicalHistoryService;
        private readonly IIllnessService _illnessService;
        private readonly IMapper _mapper;
        public MedicalHistoryController(IMapper mapper, IMedicalHistoryService medicalHistoryService, IIllnessService illnessService)
        {
            _mapper = mapper;
            _medicalHistoryService = medicalHistoryService;
            _illnessService = illnessService;
        }
        public IActionResult Index()
        {
            return View();
        }
        [HttpGet]
        public IActionResult AddIllnessToMedicalHistory(long illnessId)
        {
            var illness = _illnessService.GetIllnessById((int)illnessId);
            if (illness == null)
            {
                return NotFound($"Illness with ID {illnessId} not found.");
            }
            var medicalHistoryId = illness.MedicalHistoryId;
            var medicalHistory = _medicalHistoryService.GetMedicalHistoryById((int)medicalHistoryId);
            var medicalHistoryVM = _mapper.Map<MedicalHistoryVM>(medicalHistory);
            return View(medicalHistoryVM);
        }
        [HttpPost]
        public IActionResult AddIllnessToMedicalHistory(long illnessId, MedicalHistoryVM medicalHistoryVM)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var result = _medicalHistoryService.AddIllness(illnessId, medicalHistoryVM.Id);
            var patientId = result.PatientId;
            return RedirectToAction("Details", "Patient", new { id = patientId });
        }
    }
}
