using ePraksa.Domain.Entities.Identity;
using ePraksa.Domain.Entities.Shared;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ePraksa.Infrastructure.Database.Seeders;

public static class DynamicDataSeeder
{
    public static async Task SeedAsync(DatabaseContext context)
    {
        await context.Database.EnsureCreatedAsync();

        await SeedUsersAsync(context);
        await SeedCitiesAsync(context);
        await SeedTechnologiesAsync(context);
    }

    // ---------------- USERS ----------------
    private static async Task SeedUsersAsync(DatabaseContext context)
    {
        if (await context.Users.AnyAsync())
            return;

        var hasher = new PasswordHasher<User>();

        var users = new List<User>
        {
            new User
            {
                Email = "student@fit.ba",
                PasswordHash = hasher.HashPassword(null!, "Student123!"),
                UserType = "student",
                IsActive = true,
                RegistrationDate = DateTime.UtcNow
            },
            new User
            {
                Email = "company@fit.ba",
                PasswordHash = hasher.HashPassword(null!, "Company123!"),
                UserType = "company",
                IsActive = true,
                RegistrationDate = DateTime.UtcNow
            },
            new User
            {
                Email = "admin@fit.ba",
                PasswordHash = hasher.HashPassword(null!, "Admin123!"),
                UserType = "admin",
                IsActive = true,
                RegistrationDate = DateTime.UtcNow
            }
        };

        context.Users.AddRange(users);
        await context.SaveChangesAsync();
        Console.WriteLine("✅ Dynamic seed: Users added.");
    }

    // ---------------- CITIES ----------------
    private static async Task SeedCitiesAsync(DatabaseContext context)
    {
        if (await context.Cities.AnyAsync())
            return;

        var cities = new List<City>
        {
            new City { Name = "Mostar" },
            new City { Name = "Sarajevo" },
            new City { Name = "Sanski Most" },
            new City { Name = "Tuzla" },
            new City { Name = "Zenica" }
        };

        context.Cities.AddRange(cities);
        await context.SaveChangesAsync();
        Console.WriteLine("✅ Dynamic seed: Cities added.");
    }

    // ---------------- TECHNOLOGIES ----------------
    private static async Task SeedTechnologiesAsync(DatabaseContext context)
    {
        if (await context.Technologies.AnyAsync())
            return;

        var technologies = new List<Technology>
        {
            new Technology { Name = ".NET" },
            new Technology { Name = "Angular" },
            new Technology { Name = "React" },
            new Technology { Name = "SQL" },
            new Technology { Name = "Azure" }
        };

        context.Technologies.AddRange(technologies);
        await context.SaveChangesAsync();
        Console.WriteLine("✅ Dynamic seed: Technologies added.");
    }
}
