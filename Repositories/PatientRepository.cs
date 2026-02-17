using ClinicBookingSystem.Models;
using ClinicBookingSystem.Data;
using ClinicBookingSystem.Models;

namespace ClinicBookingSystem.Repositories;


public class PatientRepository : GenericRepository<Patient>
{
    public PatientRepository(ApplicationDbContext context) : base(context) { }
}
