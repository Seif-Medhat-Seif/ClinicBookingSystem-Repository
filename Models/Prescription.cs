namespace ClinicBookingSystem.Models
{
    public class Prescription
    {
        // Shared PK and FK
        public int AppointmentId { get; set; }

        public string Medicine { get; set; }
        public string Dosage { get; set; }
        public decimal ConsultationFee { get; set; }

        // Navigation Property
        public virtual Appointment Appointment { get; set; } // must
    }

}

