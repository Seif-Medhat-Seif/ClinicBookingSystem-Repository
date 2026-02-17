using ClinicBookingSystem.Models;
using ClinicBookingSystem.ViewModels;
using ClinicBookingSystem.Data;
using ClinicBookingSystem.Models;
using ClinicBookingSystem.Models;
using ClinicBookingSystem.Repositories;
using ClinicBookingSystem.ViewModels;
using ClinicBookingSystem.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace ClinicBookingSystem.Controllers
{
    public class AppointmentController : Controller
    {
        private readonly IGenericRepository<Appointment> _AppRepo;
        private readonly IGenericRepository<Doctor> _repo;
        private readonly IGenericRepository<Patient> _patrepo;

        public AppointmentController(IGenericRepository<Doctor> repo, IGenericRepository<Appointment> apprepo, IGenericRepository<Patient> patrepo)
        {
            _patrepo = patrepo;
            _repo = repo;
            _AppRepo= apprepo;
        }
        public async Task<IActionResult> NewAppointment(int id)
        {
            PatientBookAppointmentViewModel pvm = new();

            pvm.Doctor = await _repo.GetByIdAsync(id);
            var Oc = await _AppRepo.GetAllAsync();

            pvm.OccupiedSlots = Oc.Where(a => a.IsBook && a.DoctorId == id)
                                .Select(a => a.Time)
                                .ToList();

            return View("New", pvm);
        }

        [HttpPost]
        public async Task<IActionResult> SaveNew(int id, PatientBookAppointmentViewModel pvm)
        {
            var doctor = await _repo.GetByIdAsync(id);
            if (doctor == null) return NotFound();
            if (ModelState.IsValid)
            {
                // أولاً، جلب الدكتور من قاعدة البيانات
              

                // إنشاء المريض أولاً
                Patient patient = new()
                {
                    Name = pvm.PatientName,
                    Age = pvm.Age,
                    Phone = pvm.Phone,
                    Gender = pvm.Gender
                };
                await _patrepo.AddAsync(patient);
                await _patrepo.SaveChangesAsync(); // مهم تحفظ علشان يبقى عنده Id

                // إنشاء الموعد بعد حفظ المريض
                Appointment appointment = new()
                {
                    DoctorId = doctor.Id,
                    PatientId =  patient.Id,  // لازم يكون موجود
                    Date = pvm.Date,
                    Time = pvm.Time,
                    IsBook = true
                };

                await _AppRepo.AddAsync(appointment);
                await _AppRepo.SaveChangesAsync();

                return RedirectToAction("Index", "Doctor");
            }

            // لو فيه خطأ في ModelState
            pvm.Doctor = doctor;
            return View("New", pvm);
        }
        public async Task<IActionResult> MyAppointment(int id)
        {
            PatientBookAppointmentViewModel pvm = new();
            pvm.Doctor = await _repo.GetByIdAsync(id);

            var app = await _AppRepo.GetAllAsync();
            pvm.Doctor.Appointments = app
                                        .Where(a => a.DoctorId == id && a.IsBook)
                                        .ToList();

            return View("MyAppointment", pvm);
        }
    }
}
