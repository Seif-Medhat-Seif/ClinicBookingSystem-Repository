namespace ClinicBookingSystem.Models.Data.Seed;

using Microsoft.AspNetCore.Identity;

public static class SeedRoles
{
    public static async Task SeedAsync(RoleManager<IdentityRole> roleManager)
    {
        string[] roleNames = ["Admin", "Doctor" , "Patient"];

        foreach (var roleName in roleNames)
        {
            if (!await roleManager.RoleExistsAsync(roleName))
            {
                await roleManager.CreateAsync(new IdentityRole(roleName));
            }
        }
    }
}
