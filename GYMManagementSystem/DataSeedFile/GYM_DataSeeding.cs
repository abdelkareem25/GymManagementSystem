using GYMManagementSystem.Context;
using GYMManagementSystem.Entites;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace GYMManagementSystem.DataSeedFile
{
    public static class GYM_DataSeeding
    {
        // function to Seed data into the database
        public static async Task SeedData(GYM_DbContext context,string SeedFilePath,ILogger logger, IWebHostEnvironment environment, CancellationToken ct = default)
        {
            try
            {
                if(!await context.plans.AnyAsync(ct))
                {
                    //var plans = LoadDataFromJson<Plan>(SeedFilePath, "Plans", environment);
                    var plans = LoadDataFromJson<Plan>("Plans.json","files",environment);
                    if (plans.Count > 0)
                    {
                        await context.plans.AddRangeAsync(plans, ct);
                        logger.LogInformation("Plans seeded successfully from {Count}.", plans.Count);
                    }
                }
                if(context.ChangeTracker.HasChanges())
                {
                    await context.SaveChangesAsync(ct);
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occurred while seeding the database.");
                throw;
            }   
        }
        // fuction to read the data from the file
        private static List<T> LoadDataFromJson<T>(string FileName,string FolderName, IWebHostEnvironment environment)
        {
            var filePath = Path.Combine(environment.WebRootPath, FolderName, FileName);
            if(!File.Exists(filePath))
            {
                //throw new FileNotFoundException("File not found", filePath);
                throw new FileNotFoundException($"Seed file not found: {filePath}",filePath);
            }

            var data = File.ReadAllText(filePath);
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
            
            options.Converters.Add(new JsonStringEnumConverter());

            return JsonSerializer.Deserialize<List<T>>(data, options) ?? new List<T>();
        }
        

    }
}
