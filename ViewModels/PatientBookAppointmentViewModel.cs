using ClinicBookingSystem.Models;
using System.ComponentModel.DataAnnotations;

namespace ClinicBookingSystem.ViewModels
{
    public class PatientBookAppointmentViewModel
    {
        [Required]
        [Display(Name = "Name")]
        public string PatientName { get; set; }
        //public int DoctorId { get; set; }  

        [Display(Name = "Phone Number")]
        public string? Phone { get; set; }
        [Range(1, 100)]
        public int Age { get; set; }
        public char Gender { get; set; }
        public string? Time { get; set; }
        public DateOnly Date { get; set; }
        public string? Reason { get; set; }
        public Doctor? Doctor { get; set; }
        //public virtual Patient? Patient { get; set; }
        public List<string>? OccupiedSlots {  get; set; }

    }
}
