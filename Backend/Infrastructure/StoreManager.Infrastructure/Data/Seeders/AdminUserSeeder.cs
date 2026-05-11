using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StoreManager.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace StoreManager.Infrastructure.Data.Seeders
{
    public class AdminUserSeeder
    {
        public static async Task SeedAsync(IServiceProvider serviceProvider, IConfiguration configuration)
        {
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            var adminSettings = configuration.GetSection("AdminUser").Get<AdminUserSettings>();

            var existingUser = await userManager.FindByEmailAsync(adminSettings!.Email);
            if (existingUser != null)
                return;

            // create user
            var user = new ApplicationUser
            {
                FullName = adminSettings.FullName,
                Email = adminSettings.Email,
                UserName = adminSettings.Email,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            var result = await userManager.CreateAsync(user, adminSettings.Password);

            if (!result.Succeeded)
                throw new Exception("Failed to create admin user");

            // assign role
            if (!await roleManager.RoleExistsAsync(adminSettings!.Role))
                throw new Exception("Role does not exist");

            await userManager.AddToRoleAsync(user, adminSettings!.Role);

        }
    }
}
