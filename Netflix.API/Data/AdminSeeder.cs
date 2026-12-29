using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Netflix.API.Models;

namespace Netflix.API.Data
{
    public static class AdminSeeder
    {
        public static async Task SeedAsync(
            IServiceProvider services,
            IConfiguration configuration)
        {
            using var scope = services.CreateScope();

            var context = scope.ServiceProvider
                .GetRequiredService<ApplicationDbContext>();

            var adminEmail = configuration["AdminAccount:Email"];
            var adminPassword = configuration["AdminAccount:Password"];

            if (string.IsNullOrWhiteSpace(adminEmail) ||
                string.IsNullOrWhiteSpace(adminPassword))
            {
                throw new InvalidOperationException(
                    "Admin email və password konfiqurasiya edilməyib.");
            }

            // Bazada Admin varsa, yenisini yaratma
            var existingAdmin = await context.Users
                .AnyAsync(u => u.Role == "Admin");

            if (existingAdmin)
                return;

            adminEmail = adminEmail.Trim().ToLowerInvariant();

            // Bu email artıq başqa istifadəçidədirsə, xəta ver
            var existingUser = await context.Users
                .AnyAsync(u => u.Email == adminEmail);

            if (existingUser)
            {
                throw new InvalidOperationException(
                    "Admin email artıq başqa istifadəçi tərəfindən istifadə olunur.");
            }

            var admin = new Users
            {
                FirstName = "Admin",
                LastName = "Administrator",
                Email = adminEmail,
                Role = "Admin",
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            var passwordHasher = new PasswordHasher<Users>();

            admin.PasswordHash = passwordHasher.HashPassword(
                admin,
                adminPassword
            );

            await context.Users.AddAsync(admin);
            await context.SaveChangesAsync();
        }
    }
}