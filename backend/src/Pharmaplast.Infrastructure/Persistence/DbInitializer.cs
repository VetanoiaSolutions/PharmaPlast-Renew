using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Pharmaplast.Domain.Constants;
using Pharmaplast.Domain.Entities.ApplicationUserEntities;
using Pharmaplast.Domain.IRepository;

namespace Pharmaplast.Infrastructure.Persistence
{
    public class DbInitializer(
        RoleManager<ApplicationRole> _roleManager,
        UserManager<ApplicationUser> _userManager,
        IConfiguration _configuration) : IDbInitializer
    {
        public Task InitializeDatabaseAsync()
        {
            // Seed reference data here, always guarded so it is idempotent:
            //   if (!await _context.Categories.AnyAsync()) { ... }  (inject AppDbContext when you need it)
            return Task.CompletedTask;
        }

        public async Task InitializeIdentityAsync()
        {
            foreach (var roleName in new[] { RoleNames.SuperAdmin, RoleNames.Admin })
            {
                if (!await _roleManager.RoleExistsAsync(roleName))
                    await _roleManager.CreateAsync(new ApplicationRole(roleName) { Description = roleName });
            }

            if (await _userManager.Users.AnyAsync())
                return;

            // Seed admin password comes from config (user-secrets / env var "SeedAdmin__Password"), never hard-coded.
            var password = _configuration["SeedAdmin:Password"];
            if (string.IsNullOrWhiteSpace(password))
                return;   // no password configured => no seeded user (safe default for production)

            var email = _configuration["SeedAdmin:Email"] ?? "admin@example.com";
            var admin = new ApplicationUser
            {
                UserName = "SuperAdmin",
                Email = email,
                FirstName = "Super",
                LastName = "Admin",
                IsActive = true,
                CreationDate = DateTime.UtcNow
            };

            var created = await _userManager.CreateAsync(admin, password);
            if (created.Succeeded)
                await _userManager.AddToRoleAsync(admin, RoleNames.SuperAdmin);
        }
    }
}
