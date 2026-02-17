using ClinicBookingSystem.Models;
using ClinicBookingSystem.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClinicBookingSystem.Controllers
{
    public class PatientController : Controller
    {
        private readonly IGenericRepository<Patient> PatRepo;
        public PatientController(IGenericRepository<Patient> _patrepo)
        {
            PatRepo= _patrepo;
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Index()
        {
            var patients =await PatRepo.GetAllAsync();
            return View("index",patients);
        }

        [Authorize(Roles = "Admin,Patient")]
        public async Task<IActionResult> Details(int id)
        {
            var patient =await PatRepo.GetByIdAsync(id);
            return View("Details",patient);
        }

    }
}
