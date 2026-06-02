using Microsoft.AspNetCore.Identity;
using Microsoft.Identity.Client;
using SmartServiceDesk.Constants;

namespace SmartServiceDesk.Data.Seed
{
    public static class RoleSeeder
    {
        public static async Task SeedRolesAsync(RoleManager<IdentityRole> roleManager)
        {
            
            foreach (var role in AppRoles.Roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }
        }
    }
}
