using Microsoft.AspNetCore.Identity;
using static WatchList.Common.RoleConstants;
using Microsoft.EntityFrameworkCore;
using WatchList.Data.Models;

namespace WatchList.Web.Infrastructure.Extensions
{
    public static class ApplicationBuilderExtensions
    {
        public static async Task SeedRolesAsync(
            this IApplicationBuilder app)
        {
            using var scope = app.ApplicationServices.CreateScope();

            var roleManager = scope.ServiceProvider
                .GetRequiredService<RoleManager<IdentityRole>>();

            string[] roles =
            {
                UserRoleName,
                AdministratorRoleName
            };

            foreach (string role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    var result = await roleManager.CreateAsync(
                        new IdentityRole(role));

                    if (!result.Succeeded)
                    {
                        throw new InvalidOperationException(
                            $"Failed to create role: {role}");
                    }
                }
            }
            var userManager = scope.ServiceProvider
                .GetRequiredService<UserManager<ApplicationUser>>();

            var users = await userManager.Users.ToListAsync();

            foreach (var user in users)
            {
                var userRoles = await userManager.GetRolesAsync(user);

                if (userRoles.Count == 0)
                {
                    var result = await userManager.AddToRoleAsync(
                        user, UserRoleName);

                    if (!result.Succeeded)
                    {
                        throw new InvalidOperationException(
                            "Failed to assign user role.");
                    }
                }
            }
            var configuration = scope.ServiceProvider
                .GetRequiredService<IConfiguration>();

            string? adminEmail = configuration["Administrator:Email"];

            if (!string.IsNullOrWhiteSpace(adminEmail))
            {
                var admin = await userManager.FindByEmailAsync(adminEmail);

                if (admin != null &&
                    !await userManager.IsInRoleAsync(
                        admin, AdministratorRoleName))
                {
                    var result = await userManager.AddToRoleAsync(
                        admin, AdministratorRoleName);

                    if (!result.Succeeded)
                    {
                        throw new InvalidOperationException(
                            "Failed to assign administrator role.");
                    }
                }
            }
        }
    }
}