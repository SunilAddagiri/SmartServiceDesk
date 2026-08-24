//using Microsoft.AspNetCore.Identity;
//using SmartServiceDesk.Constants;
//using SmartServiceDesk.Models.Identity;

//namespace SmartServiceDesk.Data.Seed;

//public static class AdminSeeder
//{
//    public static async Task SeedAsync(IServiceProvider services)
//    {
//        var userManager =
//            services.GetRequiredService<UserManager<ApplicationUser>>();

//        var roleManager =
//            services.GetRequiredService<RoleManager<IdentityRole>>();

//        const string adminEmail = "admin@smartservicedesk.com";
//        const string adminPassword = "Admin@12345";

//        if (!await roleManager.RoleExistsAsync(AppRoles.Admin))
//        {
//            var roleResult =
//                await roleManager.CreateAsync(
//                    new IdentityRole(AppRoles.Admin));

//            if (!roleResult.Succeeded)
//            {
//                throw new InvalidOperationException(
//                    string.Join(", ",
//                        roleResult.Errors.Select(e => e.Description)));
//            }
//        }

//        var adminUser =
//            await userManager.FindByEmailAsync(adminEmail);

//        if (adminUser == null)
//        {
//            adminUser = new ApplicationUser
//            {
//                UserName = adminEmail,
//                Email = adminEmail,
//                FullName = "System Administrator",
//                EmailConfirmed = true,
//                IsActive = true
//            };

//            var createResult =
//                await userManager.CreateAsync(
//                    adminUser,
//                    adminPassword);

//            if (!createResult.Succeeded)
//            {
//                throw new InvalidOperationException(
//                    string.Join(", ",
//                        createResult.Errors.Select(e => e.Description)));
//            }
//        }

//        if (!await userManager.IsInRoleAsync(
//                adminUser,
//                AppRoles.Admin))
//        {
//            var addRoleResult =
//                await userManager.AddToRoleAsync(
//                    adminUser,
//                    AppRoles.Admin);

//            if (!addRoleResult.Succeeded)
//            {
//                throw new InvalidOperationException(
//                    string.Join(", ",
//                        addRoleResult.Errors.Select(e => e.Description)));
//            }
//        }
//    }
//}

using Microsoft.AspNetCore.Identity;
using SmartServiceDesk.Constants;
using SmartServiceDesk.Models.Identity;

namespace SmartServiceDesk.Data.Seed;

public static class AdminSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        var userManager =
            services.GetRequiredService<UserManager<ApplicationUser>>();

        const string email = "admin@smartservicedesk.com";
        const string password = "Admin@12345";

        var admin = await userManager.FindByEmailAsync(email);

        if (admin == null)
        {
            admin = new ApplicationUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true,
                FullName = "System Administrator",
                IsActive = true
            };

            var createResult =
                await userManager.CreateAsync(admin, password);

            if (!createResult.Succeeded)
            {
                throw new Exception(string.Join(
                    " | ",
                    createResult.Errors.Select(e => e.Description)));
            }
        }

        // Ensure Admin role is actually assigned
        if (!await userManager.IsInRoleAsync(admin, AppRoles.Admin))
        {
            var roleResult =
                await userManager.AddToRoleAsync(admin, AppRoles.Admin);

            if (!roleResult.Succeeded)
            {
                throw new Exception(string.Join(
                    " | ",
                    roleResult.Errors.Select(e => e.Description)));
            }
        }
    }
}