using System.Text.Json;
using Domain.Models.IdentityModule;
using Domain.Models.SchoolEntity;
using Microsoft.AspNetCore.Identity;
using Presentation.Data;

namespace Presistance.Data.DataSeed.DepartmentAndGradeSeed;

public class DataSeeding : IDataSeeding
{
    private readonly SchoolDbContext dbContext;
    public DataSeeding(SchoolDbContext _dbContext)
    {
        dbContext = _dbContext;
    }
    public void SeedData()
    {
        try
        {
            //Any Pending Migrations
            if (dbContext.Database.GetPendingMigrations().Any())
            {
                dbContext.Database.Migrate();
            }
            if (!dbContext.Grades.Any())
            {
                var g = File.ReadAllText("..\\Infrastructure\\Presistance\\Data\\DataSeed\\DepartmentAndGradeSeed\\Grades.json");
                //json to list c#
                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                };
                var Grads = JsonSerializer.Deserialize<List<Grade>>(g, options);
                if (Grads != null && Grads.Any())
                    dbContext.Grades.AddRange(Grads);
                dbContext.SaveChanges();

            }
            if (!dbContext.Departments.Any())
            {
                var D = File.ReadAllText("..\\Infrastructure\\Presistance\\Data\\DataSeed\\DepartmentAndGradeSeed\\Departments.json");
                //json to list c#
                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                };
                var departments = JsonSerializer.Deserialize<List<Department>>(D, options);
                if (departments != null && departments.Any())
                    dbContext.Departments.AddRange(departments);
                dbContext.SaveChanges();

            }
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }
}
