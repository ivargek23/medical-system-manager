using AutoMapper;
using BL.BLModels;
using BL.IServices;
using BL.Services;
using DAL.Models;
using DoctorPlatform.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DoctorPlatform.Controllers
{
    [Authorize]
    public class PrescriptionController : Controller
    {
        private readonly IPrescriptionService _prescriptionService;
        private readonly IMedicationService _medicationService;
        private readonly IPatientService _patientService;
        private readonly IDoctorService _doctorService;
        private readonly IMapper _mapper;
        public PrescriptionController(IPrescriptionService prescriptionService, IMapper mapper, IMedicationService medicationService, IPatientService patientService, IDoctorService doctorService)
        {
            _prescriptionService = prescriptionService;
            _mapper = mapper;
            _medicationService = medicationService;
            _patientService = patientService;
            _doctorService = doctorService;
        }
        public ActionResult Index()
        {
            var prescriptions = _prescriptionService.GetAll();
            var prescriptionVm = _mapper.Map<List<PrescriptionVM>>(prescriptions);

            return View(prescriptionVm);
        }

        public ActionResult Details(int id)
        {
            return View();
        }

        [HttpGet]
        public ActionResult Create(int patientId)
        {
            var prescriptionVm = new PrescriptionVM
            {
                PatientId = patientId
            };

            var medications = _medicationService.GetAll();
            var medicationVms = _mapper.Map<List<MedicationVM>>(medications);
            ViewBag.Medications = medicationVms.Select(m => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem
            {
                Value = m.Id.ToString(),
                Text = $"{m.Name} {m.Dosage}"
            });

            return View(prescriptionVm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(int patientId, PrescriptionVM prescriptionVm)
        {
            try
            {
                var doctor = _doctorService.GetDoctorByUsername(User?.Identity.Name);
                var doctorId = doctor?.Id;
                if (doctorId == null)
                {
                    return RedirectToAction("Index", "Home");
                }
                prescriptionVm.DoctorId = (long)doctorId;
                prescriptionVm.Date = DateTime.Now;
                var prescription = _mapper.Map<BLPrescription>(prescriptionVm);
                _prescriptionService.Create(prescription);

                return RedirectToAction("Details", "Patient", new { id = patientId });
            }
            catch
            {
                return View();
            }
        }

        public ActionResult Edit(int id)
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        public ActionResult Delete(int id)
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
