using ClinicBookingSystem.Models;
using ClinicBookingSystem.Models;
using System.ComponentModel.DataAnnotations;

namespace ClinicBookingSystem.Models
{
    public class Appointment
    {
        public int Id { get; set; } // PK
        public int DoctorId { get; set; } // FK -> Doctor
        public int ScheduleId { get; set; } // FK -> DoctorSchedule

        public bool IsBook { get; set; }
        public string? Time { get; set; }
        public DateOnly Date { get; set; }

        [Display(Name = "Any Reason")]
        public int? PatientId { get; set; } // Nullable FK -> Patient

        // Navigation Properties
        public virtual Doctor Doctor { get; set; }
        public virtual Patient? Patient { get; set; }
        public virtual Prescription Prescription { get; set; }
    }

}

