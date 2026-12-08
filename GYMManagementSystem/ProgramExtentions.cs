using GYMManagementSystem.Context;
using GYMManagementSystem.DataSeedFile;
using Microsoft.EntityFrameworkCore;

namespace GYMManagementSystem
{
    public static class ProgramExtentions
    {
        public static async Task MigrationAndSeedDataAsync(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<GYM_DbContext>();
            var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
            var pendingMigrations = (await dbContext.Database.GetPendingMigrationsAsync()).ToList();
            if (pendingMigrations.Count > 0)
            {
                logger.LogInformation("Applying {Count} pending migrations: {Migrations}", pendingMigrations.Count);
                await dbContext.Database.MigrateAsync();
                
            }
            var seedPath = Path.Combine(app.Environment.ContentRootPath,"wwwroot","files");
            await GYM_DataSeeding.SeedData(dbContext, seedPath, logger);
        }
    }
}
