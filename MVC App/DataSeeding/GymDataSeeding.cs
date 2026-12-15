using MVC_App.Context;
using MVC_App.Entities;
using System.Text.Json;

namespace MVC_App.DataSeeding
{
    public static class GymDataSeeding
    {
        public static async Task SeedAsync(GymDbContext dbContext , string seedPath , CancellationToken ct = default)
        {
            if (!dbContext.Plans.Any())
            {
                try
                {
                    var plans = LoadDataFromJsonFile<Plan>("plans.json", seedPath);
                    dbContext.AddRange(plans);
                    await dbContext.SaveChangesAsync(ct);
                }
                catch (Exception ex)
                {
                    // Log the exception or handle it as needed
                    Console.WriteLine($"An error occurred while seeding data: {ex.Message}");
                }
            }
            
        }

        public static IEnumerable<T> LoadDataFromJsonFile<T>(string fileName , string folderPath)
        {
            var filePath = Path.Combine(folderPath, fileName);
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException($"The file '{filePath}' was not found.");
            }

            var jsonData = File.ReadAllText(filePath);
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
            return JsonSerializer.Deserialize<IEnumerable<T>>(jsonData, options) ?? [];
        }
    }
}
