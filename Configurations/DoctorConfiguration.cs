using ClinicBookingSystem.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClinicBookingSystem.Data.Configurations
{
    public class DoctorConfiguration : IEntityTypeConfiguration<Doctor>
    {
        public void Configure(EntityTypeBuilder<Doctor> builder)
        {
            builder.HasKey(d => d.Id);

            builder.Property(d => d.Name)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(d => d.ImageUrl)
                   .HasMaxLength(250);

            builder.Property(d => d.Location)
                   .HasMaxLength(150);

            builder.Property(d => d.Specialization)
                   .HasMaxLength(100);

            builder.Property(d => d.Fee)
                   .IsRequired();

            builder.Ignore(d => d.Shift); // NotMapped

            builder.HasOne(d => d.ApplicationUser)
                   .WithMany()
                   .HasForeignKey(d => d.UserId);
        }
    }
}
