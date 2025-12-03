using AutoMapper;
using BL.BLModels;
using BL.IServices;
using DAL.Models;
using DoctorPlatform.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DoctorPlatform.Controllers
{
    [Authorize]
    public class PatientController : Controller
    {
        private readonly IPatientService _patientService;
        private readonly IMedicalHistoryService _medicalHistoryService;
        private readonly IFileService _fileService;
        private readonly IMinioService _minioService;
        private readonly IMapper _mapper;
        private readonly IConfiguration _configuration;
        private readonly DoctorPlatformContext _context;
        public PatientController(IPatientService patientService, IMapper mapper, IConfiguration configuration, DoctorPlatformContext context, IMedicalHistoryService medicalHistoryService, IMinioService minioService, IFileService fileService)
        {
            _patientService = patientService;
            _mapper = mapper;
            _configuration = configuration;
            _context = context;
            _medicalHistoryService = medicalHistoryService;
            _minioService = minioService;
            _fileService = fileService;
        }
        public ActionResult Index(SearchPatientVM searchPatientVm)
        {
            if (searchPatientVm == null)
            {
                searchPatientVm = new SearchPatientVM();
            }

            PrepareSearchViewModel(searchPatientVm);

            return View(searchPatientVm);
        }

        public ActionResult Details(int id)
        {
            var patient = _patientService.GetById(id);
            var patientVm = _mapper.Map<PatientVM>(patient);


            return View(patientVm);
        }

        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(PatientVM patientVm)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            try
            {
                var existingUser = _patientService.CheckIfPatientExists(patientVm.Oib);
                if (existingUser)
                {
                    ModelState.AddModelError("", $"Travel with that oib {patientVm.Oib} already exists");
                    return View(patientVm);
                }

                var patient = _mapper.Map<BLPatient>(patientVm);
                _patientService.Add(patient);
                var mh = _medicalHistoryService.CreateUniqueMedicalHistory(new BLMedicalHistory { PatientId = patient.Id });
                if (mh == null)
                {
                    ModelState.AddModelError("", "Medical history for patient already exists");
                    return View(patientVm);
                }
                patient.MedicalHistoryId = mh.Id;
                _patientService.Update(patient.Id, patient);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
        public ActionResult Edit(int id)
        {
            var patient = _patientService.GetById(id);
            var patientVm = _mapper.Map<PatientVM>(patient);

            return View(patientVm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, PatientVM patientVm)
        {
            try
            {
                var blPatient = _mapper.Map<BLPatient>(patientVm);
                _patientService.Update(id, blPatient);

                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        public ActionResult Delete(int id)
        {
            var patient = _patientService.GetById(id);
            var patientVm = _mapper.Map<PatientVM>(patient);

            return View(patientVm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, PatientVM patientVm)
        {
            try
            {
                var deletedPatient = _patientService.Delete(id);
                if (deletedPatient == null)
                {
                    return NotFound($"Patient with id {patientVm.Id} could not be found.");
                }

                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        private void PrepareSearchViewModel(SearchPatientVM searchPatientVm)
        {
            IQueryable<Patient> patients = _context.Patients;

            if (!string.IsNullOrEmpty(searchPatientVm.Term))
            {
                patients = patients.Where(p => p.LastName.ToLower().Contains(searchPatientVm.Term.ToLower()) || p.Oib.Contains(searchPatientVm.Term));
            }

            var filteredCount = patients.Count();
            switch ((searchPatientVm.OrderBy ?? "").ToLower())
            {
                case "last name":
                    patients = patients.OrderBy(p => p.LastName);
                    break;
                case "oib":
                    patients = patients.OrderBy(p => p.Oib);
                    break;
                default:
                    patients = patients.OrderBy(p => p.Id);
                    break;
            }

            patients = patients.Skip((searchPatientVm.Page - 1) * searchPatientVm.Size).Take(searchPatientVm.Size);

            searchPatientVm.Patients = patients.Select(x => new PatientVM
            {
                Id = x.Id,
                FirstName = x.FirstName,
                LastName = x.LastName,
                Oib = x.Oib,
                DateOfBirth = x.DateOfBirth,
                Sex = x.Sex
            }).ToList();

            var expandPages = _configuration.GetValue<int>("Paging:ExpandPages");
            searchPatientVm.LastPage = (int)Math.Ceiling(1.0 * filteredCount / searchPatientVm.Size);
            searchPatientVm.FromPager = searchPatientVm.Page > expandPages ?
                searchPatientVm.Page - expandPages :
                1;
            searchPatientVm.ToPager = (searchPatientVm.Page + expandPages) < searchPatientVm.LastPage ?
                searchPatientVm.Page + expandPages :
                searchPatientVm.LastPage;
        }

        public ActionResult ExportPatientsInCsv()
        {
            var csv = _patientService.ExportPatientsInCsv();
            var fileName = $"patients_{DateTime.Now:yyyyMMddHHmmss}.csv";
            return File(Encoding.UTF8.GetBytes(csv), "text/csv", fileName);
        }
    }
}
