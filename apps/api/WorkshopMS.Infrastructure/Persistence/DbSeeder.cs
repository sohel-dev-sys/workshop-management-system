using Microsoft.EntityFrameworkCore;
using WorkshopMS.Domain.Entities;
using WorkshopMS.Infrastructure.Identity;

namespace WorkshopMS.Infrastructure.Persistence;

public static class DbSeeder
{
    public static async Task SeedAsync(ApplicationDbContext context)
    {
        // Only seed if no users exist yet — never overwrite existing data
        if (await context.Users.AnyAsync())
        {
            return;
        }

        var hasher = new PasswordHasher();

        var adminUser = new User
        {
            FullName = "System Administrator",
            Email = "admin@workshopms.local",
            RoleId = 1, // Matches the "Admin" role seeded via HasData
            IsActive = true
        };

        adminUser.PasswordHash = hasher.Hash(adminUser, "Admin@123");

        context.Users.Add(adminUser);
        await context.SaveChangesAsync();
    }
}