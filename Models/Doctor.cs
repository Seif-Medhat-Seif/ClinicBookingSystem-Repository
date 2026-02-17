using ClinicBookingSystem.Models.Data;
using System.ComponentModel.DataAnnotations.Schema;

namespace ClinicBookingSystem.Models
{
    public class Doctor
    {
        public int Id { get; set; } // PK
        public string Name { get; set; }
        public string ImageUrl { get; set; }
        public string Location { get; set; }
        public string Specialization { get; set; }
        public string UserId { get; set; } //
        public int Fee {  get; set; }
        [NotMapped]
        public List<string> Shift = new List<string> {
                                "09:00 AM", "09:30 AM", "10:00 AM", "10:30 AM",
                                "11:00 AM", "11:30 AM", "12:00 PM", "12:30 PM",
                                "01:00 PM", "01:30 PM", "02:00 PM","02:30 PM", "03:00 PM",
                                "03:30 PM", "04:00 PM", "04:30 PM","05:00 PM"
                                };
    public virtual ApplicationUser ApplicationUser { get; set; } //
        // Navigation Property: One-to-Many
        public virtual ICollection<Appointment> Appointments { get; set; } //
    }

}