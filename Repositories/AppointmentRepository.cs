using ClinicBookingSystem.Data;
using ClinicBookingSystem.Models;

namespace ClinicBookingSystem.Repositories;


public class AppointmentRepository : GenericRepository<Appointment>
{
    public AppointmentRepository(ApplicationDbContext context) : base(context) { }
}
