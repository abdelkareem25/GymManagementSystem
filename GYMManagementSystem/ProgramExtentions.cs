using GYMManagementSystem.Context;
using GYMManagementSystem.DataSeedFile;
using GYMManagementSystem.Entites.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace GYMManagementSystem
{
    public static class ProgramExtentions
    {
        public static async Task MigrationAndSeedDataAsync(this WebApplication app)
        {
            // Apply pending migrations and seed data
            using var scope = app.Services.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<GYM_DbContext>();
            var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
            var pendingMigrations = (await dbContext.Database.GetPendingMigrationsAsync()).ToList();
            if (pendingMigrations.Count > 0)
            {
                logger.LogInformation("Applying {Count} pending migrations", pendingMigrations.Count);
                await dbContext.Database.MigrateAsync();
                
            }
            var seedPath = Path.Combine(app.Environment.ContentRootPath,"wwwroot","files");
            var environment = scope.ServiceProvider.GetRequiredService<IWebHostEnvironment>();
            await GYM_DataSeeding.SeedData(dbContext, seedPath, logger, environment);
            // Seed roles and users
            var roleManager =scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            await IdentityDataSeeding.SeedRoles(roleManager, userManager, logger);
        }
    }
}
