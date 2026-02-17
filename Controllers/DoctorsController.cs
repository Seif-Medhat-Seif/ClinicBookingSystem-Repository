using ClinicBookingSystem.Models;
using ClinicBookingSystem.Repositories;
using ClinicBookingSystem.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace  ClinicBookingSystem.Controllers;

public class DoctorsController : Controller
{
    private readonly IGenericRepository<Doctor> _doctorRepo;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;

    public DoctorsController(
        IGenericRepository<Doctor> doctorRepo,
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager)
    {
        _doctorRepo = doctorRepo;
        _userManager = userManager;
        _roleManager = roleManager;
    }

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public IActionResult Create()
    {
        return View("Create");
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> Create(DoctorViewModel model)
    {
        if (!ModelState.IsValid) 
            return View("Create");
        
        var existingUser = await _userManager.FindByEmailAsync(model.Email);

        if (existingUser != null)
        {
            ModelState.AddModelError(string.Empty, "Email address already exists");
            return View("Create");
        }
        
        var doctorUser = new ApplicationUser
        { 
            Email = model.Email,
            UserName = model.Email
        };
        
        var result = await _userManager.CreateAsync(doctorUser, model.Password);
        if (result.Succeeded)
        {
            await _userManager.AddToRoleAsync(doctorUser, "Doctor");

            var doctor = new Doctor
            {
                Name = model.Name,
                ImageUrl = model.ImageUrl ?? "Doctor.jpg",
                Location = model.Location,
                Specialization = model.Specialization,
                UserId = doctorUser.Id,
                Fee = model.Fee
            };

            await _doctorRepo.AddAsync(doctor);
            await _doctorRepo.SaveChangesAsync();
            
            
            return RedirectToAction("Index", "Home");
        }
        else
        {
            foreach (var error in  result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }
            
            return View("Create");
        }
        
    }
    
    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<IActionResult> Delete()
    {
        var model = await _doctorRepo.GetAllAsync();
        
        return View("Delete", model);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var doctor = await _doctorRepo.GetByIdAsync(id);
        if (doctor == null)
            return NotFound();

        var user = await _userManager.FindByIdAsync(doctor.UserId);

        // احذف الدكتور أولًا
        _doctorRepo.Delete(doctor);
        await _doctorRepo.SaveChangesAsync();

        if (user != null)
        {
            // إزالة كل الـ Roles المرتبطة بالمستخدم
            var roles = await _userManager.GetRolesAsync(user);
            if (roles.Any())
            {
                await _userManager.RemoveFromRolesAsync(user, roles);
            }

            // حذف المستخدم بعد إزالة كل العلاقات
            await _userManager.DeleteAsync(user);
        }

        return RedirectToAction("AdminDashBoard", "Account");
    }

}

