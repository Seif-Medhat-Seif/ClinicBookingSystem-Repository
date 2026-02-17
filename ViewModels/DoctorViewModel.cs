namespace ClinicBookingSystem.ViewModels;   
using System.ComponentModel.DataAnnotations;

public class DoctorViewModel
{
    [Required(ErrorMessage = "Doctor name is required.")]
    [StringLength(100, ErrorMessage = "Doctor name cannot exceed 100 characters.")]
    public string Name { get; set; }

    [Required(ErrorMessage = "Specialization is required.")]
    [StringLength(100, ErrorMessage = "Specialization cannot exceed 100 characters.")]
    public string Specialization { get; set; }

    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Invalid email format.")]
    public string Email { get; set; }

    [Required(ErrorMessage = "Password is required.")]
    [DataType(DataType.Password)]
    public string Password { get; set; }

    // [Required(ErrorMessage = "Profile image URL is required.")]
    // [Url(ErrorMessage = "Invalid URL format.")]
    public string? ImageUrl { get; set; }

    [Required(ErrorMessage = "Location is required.")]
    [StringLength(200, ErrorMessage = "Location cannot exceed 200 characters.")]
    public string Location { get; set; }

    [Required(ErrorMessage = "Fee is required")]
    [Range(50, 1000)]
    public int Fee { get; set; }
}