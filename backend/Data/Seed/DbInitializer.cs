using FixIt.Api.Entities;
using FixIt.Api.Helpers;
using Microsoft.AspNetCore.Identity;

namespace FixIt.Api.Data.Seed;

public static class DbInitializer
{
    public static async Task InitializeAsync(IServiceProvider serviceProvider)
    {
        var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var logger = serviceProvider.GetRequiredService<ILogger<ApplicationDbContext>>();

        foreach (var role in AppRoles.All)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                var result = await roleManager.CreateAsync(new IdentityRole(role));
                if (result.Succeeded)
                {
                    logger.LogInformation("Created role: {Role}", role);
                }
                else
                {
                    logger.LogWarning("Failed to create role {Role}: {Errors}",
                        role, string.Join(", ", result.Errors.Select(e => e.Description)));
                }
            }
        }

        await EnsureSystemUserAsync(userManager, logger);
        await DataSeeder.SeedDemoDataAsync(serviceProvider, serviceProvider.GetRequiredService<IConfiguration>());
    }

    private static async Task EnsureSystemUserAsync(UserManager<ApplicationUser> userManager, ILogger logger)
    {
        var systemUser = await userManager.FindByEmailAsync(AppUsers.SystemEmail);
        if (systemUser != null)
        {
            return;
        }

        systemUser = new ApplicationUser
        {
            UserName = AppUsers.SystemEmail,
            Email = AppUsers.SystemEmail,
            FullName = "FixIt System",
            Department = "System",
            EmailConfirmed = true,
            IsActive = true
        };

        var result = await userManager.CreateAsync(systemUser, "FixIt_System!2024");
        if (result.Succeeded)
        {
            await userManager.AddToRoleAsync(systemUser, AppRoles.Supervisor);
            logger.LogInformation("Created system user for automated actions.");
        }
        else
        {
            logger.LogWarning("Failed to create system user: {Errors}",
                string.Join(", ", result.Errors.Select(e => e.Description)));
        }
    }
}
