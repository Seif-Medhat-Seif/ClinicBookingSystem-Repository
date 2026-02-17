using ClinicBookingSystem.Data;
using ClinicBookingSystem.Models;

namespace  ClinicBookingSystem.Repositories;

public class PrescriptionRepository : GenericRepository<Prescription>
{
    public PrescriptionRepository(ApplicationDbContext context) : base(context) { }
}


