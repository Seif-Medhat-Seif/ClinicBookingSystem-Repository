using ClinicBookingSystem.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClinicBookingSystem.Data.Configurations
{
    public class PrescriptionConfiguration : IEntityTypeConfiguration<Prescription>
    {
        public void Configure(EntityTypeBuilder<Prescription> builder)
        {
            builder.HasKey(p => p.AppointmentId); // Shared PK & FK

            builder.Property(p => p.Medicine)
                   .IsRequired()
                   .HasMaxLength(200);

            builder.Property(p => p.Dosage)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(p => p.ConsultationFee)
                   .HasColumnType("decimal(10,2)")
                   .IsRequired();

            builder.HasOne(p => p.Appointment)
                   .WithOne(a => a.Prescription)
                   .HasForeignKey<Prescription>(p => p.AppointmentId);
        }
    }
}
