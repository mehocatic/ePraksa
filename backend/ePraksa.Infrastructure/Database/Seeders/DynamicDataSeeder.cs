using ePraksa.Domain.Entities.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ePraksa.Infrastructure.Database.Seeders;

public static class DynamicDataSeeder
{
    public static async Task SeedAsync(DatabaseContext context)
    {
        await SeedUsersAsync(context);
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
}
