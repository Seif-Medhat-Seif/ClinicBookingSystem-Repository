namespace ClinicBookingSystem.ViewModels;

using System.ComponentModel.DataAnnotations;

public class DoctorRegisterViewModel : UserViewModel
{
    [Required(ErrorMessage = "Name is required")]
    public string Name { get; set; }

    [Required(ErrorMessage = "Image URL is required")]
    [Url(ErrorMessage = "Invalid URL format")]
    public string ImageUrl { get; set; }

    [Required(ErrorMessage = "Location is required")]
    public string Location { get; set; }

    [Required(ErrorMessage = "Specialization is required")]
    public string Specialization { get; set; }
}
