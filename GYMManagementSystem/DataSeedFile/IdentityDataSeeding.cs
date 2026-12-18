using GYMManagementSystem.Entites.Identity;
using Microsoft.AspNetCore.Identity;

namespace GYMManagementSystem.DataSeedFile
{
    public static class IdentityDataSeeding
    {
        public static async Task SeedRoles(RoleManager<IdentityRole> roleManager, UserManager<ApplicationUser> userManager, ILogger logger)
        {
            try
            {

                if (!roleManager.Roles.Any())
                {
                    await roleManager.CreateAsync(new IdentityRole("SuperAdmin"));
                    await roleManager.CreateAsync(new IdentityRole("Admin"));
                }

                if (!userManager.Users.Any())
                {
                    var superAdmin = new ApplicationUser
                    {
                        UserName = "superadmin",
                        Email = "superadmin@example.com",
                        EmailConfirmed = true,
                        PhoneNumber = "1234567890",
                    };
                    var admin = new ApplicationUser
                    {
                        UserName = "admin",
                        Email = "admin@example.com",
                        EmailConfirmed = true,
                        PhoneNumber = "0987654321",
                    };

                    var superAdminResult = await userManager.CreateAsync(superAdmin, "SuperAdmin@123");
                    if (superAdminResult.Succeeded) await userManager.AddToRoleAsync(superAdmin, "SuperAdmin");
                    else
                    {
                        logger.LogError("Failed to create SuperAdmin user: {Errors}", string.Join(", ", superAdminResult.Errors.Select(e => e.Description)));
                    }

                    var adminResult = await userManager.CreateAsync(admin, "Admin@123");
                    if (adminResult.Succeeded) await userManager.AddToRoleAsync(admin, "Admin");
                    else
                    {
                        logger.LogError("Failed to create Admin user: {Errors}", string.Join(", ", adminResult.Errors.Select(e => e.Description)));
                    }
                }
            }
            catch (Exception ex)
            {
                logger.LogError($"An error occurred while seeding identity data.{ex.Message}");
                throw;
            }

        }
    }
}

