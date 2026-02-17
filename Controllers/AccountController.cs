using ClinicBookingSystem.Models;
using ClinicBookingSystem.Models;
using ClinicBookingSystem.Repositories;
using ClinicBookingSystem.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ClinicBookingSystem.Controllers;

public class AccountController : Controller
{
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IGenericRepository<Patient> _patientRepo;

    public AccountController(SignInManager<ApplicationUser> signInManager, UserManager<ApplicationUser> userManager, IGenericRepository<Patient> patientRepo)
    {
        _signInManager = signInManager;
        _userManager = userManager;
        _patientRepo = patientRepo;
    }

    [HttpGet]
    public IActionResult Login()
    {
        return View("Login");
    }

    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View("Login");
        }

        var user = await _userManager.FindByEmailAsync(model.Email);
        if (user == null)
        {
            ModelState.AddModelError(string.Empty, "Invalid login attempt.");
            return View("Login");
        }

        var result = await _signInManager.PasswordSignInAsync(user, model.Password, model.RememberMe, false);

        if (result.Succeeded)
        {
            var roles = await _userManager.GetRolesAsync(user);

            if (roles.Contains("Admin"))
            {
                return RedirectToAction("AdminDashBoard", "Account");
            }
            else if (roles.Contains("Doctor"))
            {

            }
            else
            {

            }

            return RedirectToAction("Index", "Home");
        }

        ModelState.AddModelError(string.Empty, "Invalid login attempt.");
        return View("Login");
    }

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public IActionResult AdminDashBoard()
    {
        return View("AdminDashBoard");
    }

    [HttpGet]
    public IActionResult Register()
    {
        return View("Register");
    }

    [HttpPost]
    public async Task<IActionResult> Register(PatientRegisterViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var user = new ApplicationUser
        {
            Email = model.Email,
            UserName = model.Email,
        };

        var result = await _userManager.CreateAsync(user, model.Password);

        if (result.Succeeded)
        {
            var roleResult = await _userManager.AddToRoleAsync(user, "Patient");

            if (!roleResult.Succeeded)
            {
                foreach (var error in roleResult.Errors)
                    ModelState.AddModelError("", error.Description);

                return View(model);
            }

            var patient = new Patient
            {
                Name = model.Name,
                UserId = user.Id,
                Phone = model.Phone
            };

            await _patientRepo.AddAsync(patient);
            await _patientRepo.SaveChangesAsync();

            await _signInManager.SignInAsync(user, true);


            return RedirectToAction("Index", "Home");
        }

        foreach (var error in result.Errors)
            ModelState.AddModelError("", error.Description);

        return View(model);
    }



    [Authorize]
    [HttpPost]
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();
        return RedirectToAction("Login", "Account");
    }

        [Authorize(Roles = "Admin")]
    [HttpPost]
    public IActionResult Dashboard()
        {
            return View("AdminDashBoard");
        }
    
}