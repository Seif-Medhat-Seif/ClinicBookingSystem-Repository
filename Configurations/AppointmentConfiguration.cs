using ClinicBookingSystem.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClinicBookingSystem.Data.Configurations
{
    public class AppointmentConfiguration : IEntityTypeConfiguration<Appointment>
    {
        public void Configure(EntityTypeBuilder<Appointment> builder)
        {
            builder.HasKey(a => a.Id);

            builder.Property(a => a.IsBook)
                   .IsRequired();

            builder.Property(a => a.Time)
                   .IsRequired();

            builder.Property(a => a.Date)
                   .IsRequired();

            // Relationships
            builder.HasOne(a => a.Doctor)
                   .WithMany(d => d.Appointments)
                   .HasForeignKey(a => a.DoctorId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(a => a.Patient)
                   .WithMany(p => p.Appointments)
                   .HasForeignKey(a => a.PatientId)
                   .OnDelete(DeleteBehavior.SetNull);

            builder.HasOne(a => a.Prescription)
                   .WithOne(p => p.Appointment)
                   .HasForeignKey<Prescription>(p => p.AppointmentId);
        }
    }
}
