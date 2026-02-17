

namespace ClinicBookingSystem.Models
{
    public class Patient
    {
        public int Id { get; set; } // PK
        public string Name { get; set; }
        public string Phone { get; set; }
        public int Age { get; set; }
        public char Gender { get; set; }
        public string? UserId { get; set; }
        public virtual ApplicationUser ApplicationUser { get; set; }
        public virtual ICollection<Appointment> Appointments { get; set; }
    }

}

