using ClinicBookingSystem.Models;
using ClinicBookingSystem.Repositories;
using ClinicBookingSystem.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace ClinicBookingSystem.Controllers
{
    public class DoctorController : Controller
    {
        private readonly IGenericRepository<Doctor> _doctorRepo;
        private readonly IGenericRepository<Appointment> _AppRepo;
        public DoctorController(IGenericRepository<Doctor> repo, IGenericRepository<Appointment> apprepo)
        {
            _doctorRepo = repo;
            _AppRepo = apprepo;
        }
        public async Task<IActionResult> Index()
        {
            var doctors =await _doctorRepo.GetAllAsync();
            return View("Index",doctors);
        }
        public async Task<IActionResult> Details(int id)
        {
            var doctor = await _doctorRepo.GetByIdAsync(id);
            if (doctor == null) return NotFound();
            

            return View("Details",doctor);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var doctor = await _doctorRepo.GetByIdAsync(id);
            if (doctor == null) return NotFound();

            EditDoctorViewModel DocVM = new();
            DocVM.Id = doctor.Id;
            DocVM.Name = doctor.Name;
            DocVM.Fee = doctor.Fee;
            DocVM.ImageUrl = doctor.ImageUrl;
            DocVM.Location = doctor.Location;
            DocVM.Specialization = doctor.Specialization;

            return View("Edit",DocVM);
        }

        [HttpPost]
        public async Task<IActionResult> SaveEdit(int id, EditDoctorViewModel DocVM)
        {
            if (!ModelState.IsValid)
                return View("Edit", DocVM);

            Doctor docFromDb = await _doctorRepo.GetByIdAsync(id);
            docFromDb.Name = DocVM.Name;
            docFromDb.Specialization = DocVM.Specialization;
            docFromDb.Location = DocVM.Location;
            docFromDb.Fee = DocVM.Fee;
            docFromDb.ImageUrl = DocVM.ImageUrl;

            _doctorRepo.Update(docFromDb); // Attach + mark as Modified
            await _doctorRepo.SaveChangesAsync();

            return RedirectToAction("Index");
        }


    }
}
