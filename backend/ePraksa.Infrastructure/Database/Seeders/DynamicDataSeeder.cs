using ePraksa.Domain.Entities.Identity;
using ePraksa.Domain.Entities.Shared;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ePraksa.Infrastructure.Database.Seeders;

public static class DynamicDataSeeder
{
    public static async Task SeedAsync(DatabaseContext context)
    {
        await SeedUsersAsync(context);
        await SeedCitiesAsync(context);

    }

    private static async Task SeedUsersAsync(DatabaseContext context)
    {
        if (await context.Users.AnyAsync()) return;

        var hasher = new PasswordHasher<User>();

        var admin = new User
        {
            Email = "admin@epraksa.local",
            PasswordHash = hasher.HashPassword(null!, "Admin123!"),
            UserType = "admin",
            IsEnabled = true
        };

        var company = new User
        {
            Email = "company@epraksa.local",
            PasswordHash = hasher.HashPassword(null!, "Company123!"),
            UserType = "company",
            IsEnabled = true
        };

        var student = new User
        {
            Email = "student@epraksa.local",
            PasswordHash = hasher.HashPassword(null!, "Student123!"),
            UserType = "student",
            IsEnabled = true
        };

        context.Users.AddRange(admin, company, student);
        await context.SaveChangesAsync();

        Console.WriteLine("✅ Dynamic seed: demo users added.");
    }
    private static async Task SeedCitiesAsync(DatabaseContext context)
    {
        if (await context.Cities.AnyAsync()) return;

        var cities = new List<City>
    {
        new City { Name = "Sarajevo" },
        new City { Name = "Mostar" },
        new City { Name = "Tuzla" },
        new City { Name = "Banja Luka" },
        new City { Name = "Zenica" },
        new City { Name = "Sanski Most" }
    };

        context.Cities.AddRange(cities);
        await context.SaveChangesAsync();

        Console.WriteLine("✅ Dynamic seed: cities added.");
    }

}
