using AutoMapper;
using BL;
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
    public class MedicationController : Controller
    {
        private readonly IMedicationService _medicationService;
        private readonly IMapper _mapper;
        public MedicationController(IMedicationService medicationService, IMapper mapper)
        {
            _medicationService = medicationService;
            _mapper = mapper;
        }
        public ActionResult Index()
        {
            var medications = _medicationService.GetAll();
            var medicationVms = _mapper.Map<List<MedicationVM>>(medications);

            return View(medicationVms);
        }

        // GET: MedicationController/Details/5
        public ActionResult Details(int id)
        {
            var medication = _medicationService.GetById(id);
            var medicationVm = _mapper.Map<MedicationVM>(medication);

            return View(medicationVm);
        }

        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(MedicationVM medicationVm)
        {
            try
            {
                medicationVm.TypeOfMedication = (TypeOfMedication)Enum.Parse(typeof(TypeOfMedication), medicationVm.TypeOfMedication.ToString());
                var medication = _mapper.Map<BLMedication>(medicationVm);

                _medicationService.Add(medication);

                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        public ActionResult Edit(int id)
        {
            var medication = _medicationService.GetById(id);
            var medicationVm = _mapper.Map<MedicationVM>(medication);

            return View(medicationVm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, MedicationVM medicationVm)
        {
            try
            {
                medicationVm.TypeOfMedication = (TypeOfMedication)Enum.Parse(typeof(TypeOfMedication), medicationVm.TypeOfMedication.ToString());
                var medication = _mapper.Map<BLMedication>(medicationVm);
                _medicationService.Update((long)id, medication);

                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        public ActionResult Delete(int id)
        {
            var medication = _medicationService.GetById(id);
            var medicationVm = _mapper.Map<MedicationVM>(medication);

            return View(medicationVm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, MedicationVM medicationVm)
        {
            try
            {
                _medicationService.Delete(id);

                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
