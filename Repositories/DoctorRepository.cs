using ClinicBookingSystem.Data;
using ClinicBookingSystem.Models;

namespace ClinicBookingSystem.Repositories;

public class DoctorRepository: GenericRepository<Doctor>
{
    public DoctorRepository(ApplicationDbContext context) : base(context) { }
}