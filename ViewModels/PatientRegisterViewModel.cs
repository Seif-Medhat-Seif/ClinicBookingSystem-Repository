using System.ComponentModel.DataAnnotations;

namespace ClinicBookingSystem.ViewModels
{
    public class PatientRegisterViewModel
    {
        [Required(ErrorMessage = "Name is required")]
        [StringLength(50, ErrorMessage = "Name can't be longer than 50 characters")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid Email Address")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Password is required")]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [Required(ErrorMessage = "Gender is required")]
        [StringLength(1, ErrorMessage = "Gender must be a single character like 'M' or 'F'")]
        [RegularExpression("^[MFmf]$", ErrorMessage = "Gender must be 'M' for Male or 'F' for Female")]
        public string Gender { get; set; } // M or F

        [Required(ErrorMessage = "Age is required")]
        [Range(1, 120, ErrorMessage = "Age must be between 1 and 120")]
        public int Age { get; set; }

        [Required(ErrorMessage = "Phone number is required")]
        [Phone(ErrorMessage = "Invalid phone number")]
        [StringLength(15, MinimumLength = 10, ErrorMessage = "Phone number must be between 10 and 15 digits")]
        public string Phone { get; set; }
    }
}