using Klikava.Models.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Klikava.Data
{
    public static class DbSeeder
    {
        public static async Task SeedAsync(WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

            await db.Database.MigrateAsync();

            foreach (var role in Roles.All)
            {
                if (!await roleManager.RoleExistsAsync(role))
                    await roleManager.CreateAsync(new IdentityRole(role));
            }

            var seedUsers = app.Configuration.GetSection("SeedUsers").Get<List<SeedUser>>() ?? new();

            foreach (var s in seedUsers)
            {
                if (await userManager.FindByEmailAsync(s.Email) != null)
                    continue;

                var user = new ApplicationUser
                {
                    UserName = s.Email,
                    Email = s.Email,
                    EmailConfirmed = true,
                    FirstName = s.FirstName,
                    LastName = s.LastName
                };

                var result = await userManager.CreateAsync(user, s.Password);
                if (result.Succeeded)
                    await userManager.AddToRoleAsync(user, s.Role);
            }

            if (!await db.Categories.AnyAsync())
            {
                db.Categories.AddRange(
                    new Category { Name = "Home and comfort" },
                    new Category { Name = "Kitchen" },
                    new Category { Name = "Beauty and care" },
                    new Category { Name = "Goods for children" },
                    new Category { Name = "Office" }
                );
                await db.SaveChangesAsync();
            }

            await ProductSeeder.SeedAsync(db, userManager);
        }
    }

    public class SeedUser
    {
        public string Email { get; set; } = "";
        public string Password { get; set; } = "";
        public string Role { get; set; } = "";
        public string FirstName { get; set; } = "";
        public string LastName { get; set; } = "";
    }
}