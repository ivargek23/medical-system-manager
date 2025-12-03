using AutoMapper;
using BL.BLModels;
using BL.IServices;
using DAL.IRepositories;
using DoctorPlatform.ViewModels;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace DoctorPlatform.Controllers
{
    public class DoctorController : Controller
    {
        private readonly IDoctorService _doctorService;
        private readonly IMapper _mapper;
        public DoctorController(IDoctorService doctorService, IMapper mapper)
        {
            _doctorService = doctorService;
            _mapper = mapper;
        }
        public IActionResult Login()
        {
            return View();
        }


        [HttpPost]
        public IActionResult Login(DoctorLoginVM doctorLoginVm)
        {
            try
            {
                var genericLoginFail = "Invalid username or password";

                var doctorLogin = _mapper.Map<BLDoctorLogin>(doctorLoginVm);
                var existingDoctor = _doctorService.CheckIfDoctorExists(doctorLogin.Username);
                if (existingDoctor == null)
                {
                    ModelState.AddModelError("", genericLoginFail);
                    return View();
                }
                var doctor = _doctorService.CheckLoginCredentials(doctorLogin);
                if (doctor == null)
                {
                    ModelState.AddModelError("", genericLoginFail);
                    return View();
                }

                var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, doctor.Username),
                new Claim(ClaimTypes.NameIdentifier, doctor.Id.ToString())
            };

                var claimsIdentity = new ClaimsIdentity(
                    claims,
                    CookieAuthenticationDefaults.AuthenticationScheme);

                var authProperties = new AuthenticationProperties();

                Task.Run(async () =>
                    await HttpContext.SignInAsync(
                        CookieAuthenticationDefaults.AuthenticationScheme,
                        new ClaimsPrincipal(claimsIdentity),
                        authProperties)
                ).GetAwaiter().GetResult();

                return RedirectToAction("Index", "Patient");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw;
            }
        }

        public IActionResult Register()
        {
            return View();
        }


        [HttpPost]
        public IActionResult Register(DoctorVM doctorRegisterViewModel)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var doctorLogin = new DoctorLoginVM
            {
                Username = doctorRegisterViewModel.Username,
                Password = doctorRegisterViewModel.Password
            };
            var existingDoctor = _doctorService.CheckIfDoctorExists(doctorLogin.Username);
            if (existingDoctor != null)
            {
                ModelState.AddModelError("Username", "Username already exists");
                return View(doctorRegisterViewModel);
            }

            var blDoctor = _mapper.Map<BLDoctor>(doctorRegisterViewModel);
            var doctor = _doctorService.Register(blDoctor);
            var doctorVm = _mapper.Map<DoctorVM>(doctor);
            return RedirectToAction("RegisterConfirmation", doctorVm);
    }

    public IActionResult RegisterConfirmation(DoctorVM doctor)
    {
        return View(doctor);
    }

    public IActionResult Logout()
    {
        Task.Run(async () =>
            await HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme)
        ).GetAwaiter().GetResult();
        this.HttpContext.User = null;

        return View();
    }

    public IActionResult ProfileDetails()
        {
            var username = HttpContext.User.Identity.Name;

            var blUser = _doctorService.GetDoctorByUsername(username);
            var userVm = _mapper.Map<DoctorVM>(blUser);

            return View(userVm);
        }
}
}
