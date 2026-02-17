using ClinicBookingSystem.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClinicBookingSystem.Data.Configurations
{
    public class PatientConfiguration : IEntityTypeConfiguration<Patient>
    {
        public void Configure(EntityTypeBuilder<Patient> builder)
        {
            builder.HasKey(p => p.Id);

            builder.Property(p => p.Name)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(p => p.Phone)
                   .HasMaxLength(20);

            builder.Property(p => p.Age)
                   .IsRequired();

            builder.Property(p => p.Gender)
                   .IsRequired();

            builder.HasOne(p => p.ApplicationUser)
                   .WithMany()
                   .HasForeignKey(p => p.UserId);

            builder.HasMany(p => p.Appointments)
                   .WithOne(a => a.Patient)
                   .HasForeignKey(a => a.PatientId);
        }
    }
}
