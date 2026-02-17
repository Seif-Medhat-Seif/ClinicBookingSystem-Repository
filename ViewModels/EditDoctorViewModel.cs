using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace ClinicBookingSystem.ViewModels
{
    public class EditDoctorViewModel
    {
        public int Id { get; set; } // PK
        [Required]
        [MaxLength(30)]
        [RegularExpression("^[a-zA-Z ]+$", ErrorMessage = "Name must contain only letters and spaces.")]
        public string Name { get; set; }

        [RegularExpression(@".*\.(jpg|png|svg)$", ErrorMessage = "Image must be a .jpg, .png, or .svg file.")]
        public string ImageUrl { get; set; }
        public string Location { get; set; }
        public string Specialization { get; set; }

        [Range(50, 1000)]
        public int Fee { get; set; }
    }
}
