using Microsoft.AspNetCore.Identity;

namespace TmsApi.Infrastructure.Identity;

public static class IdentitySeeder
{
    public static async Task SeedAsync(
        UserManager<TmsUser> userManager,
        RoleManager<IdentityRole> roleManager)
    {
        // Create roles
        string[] roles =
        {
            "Admin",
            "Instructor",
            "Student"
        };

        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(
                    new IdentityRole(role));
            }
        }

        // Create Admin
        var adminEmail = "admin@tms.com";

        var admin = await userManager.FindByEmailAsync(
            adminEmail);

        if (admin == null)
        {
            admin = new TmsUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                FirstName = "System",
                LastName = "Administrator",
                EmailConfirmed = true
            };

            var result = await userManager.CreateAsync(
                admin,
                "AdminPassword123!");

            if (!result.Succeeded)
            {
                throw new Exception(
                    string.Join(
                        ", ",
                        result.Errors.Select(e => e.Description)));
            }
        }

        // Make sure the user has Admin role
        if (!await userManager.IsInRoleAsync(admin, "Admin"))
        {
            await userManager.AddToRoleAsync(
                admin,
                "Admin");
        }
    }
}