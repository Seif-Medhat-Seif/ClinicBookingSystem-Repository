using ClinicBookingSystem.Models;
using ClinicBookingSystem.Models.Data.Seed;
using Microsoft.AspNetCore.Identity;

namespace ClinicBookingSystem.Extensions
{
    public static class ApplicationBuilderExtensions
    {
        public static async Task SeedDataAsync(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var services = scope.ServiceProvider;

            var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();

            try
            {
                // 1) Seed Roles
                await SeedRoles.SeedAsync(roleManager);

                // 2) Seed Admin User
                await SeedAdminUser.SeedAsync(userManager);
            }
            catch (Exception ex)
            {
                var logger = services.GetRequiredService<ILogger<Program>>();
                logger.LogError(ex, "An error occurred while seeding the database.");
            }
        }
    }
}