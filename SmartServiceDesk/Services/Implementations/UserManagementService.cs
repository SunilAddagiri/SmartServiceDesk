using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SmartServiceDesk.Models.Identity;
using SmartServiceDesk.Models.ViewModels;
using SmartServiceDesk.Services.Interfaces;

namespace SmartServiceDesk.Services.Implementations
{
    public class UserManagementService: IUserManagementService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly ILogger<UserManagementService> _logger;

        public UserManagementService(
            UserManager<ApplicationUser> userManager, 
            RoleManager<IdentityRole> roleManager, 
            ILogger<UserManagementService> logger)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _logger = logger;
        }
        public async Task<List<UserManagementViewModel>> GetUsersAysnc()
        {
            var users = await _userManager.Users
                                .AsNoTracking()
                                .OrderBy(u => u.Email)
                                .ToListAsync();

            var roles = await _roleManager.Roles
                                .AsNoTracking()
                                .OrderBy(r => r.Name)
                                .Select(r => r.Name!)
                                .ToListAsync();
            var result = new List<UserManagementViewModel>();
            foreach( var user in users)
            {
                var userRoles = await _userManager.GetRolesAsync(user);

                result.Add(new UserManagementViewModel
                {
                    UserId = user.Id,
                    FullName = user.FullName,
                    Email = user.Email ?? string.Empty,
                    CurrentRole = userRoles.FirstOrDefault() ?? "Not Assigned",
                    SelectedRole = userRoles.FirstOrDefault(),
                    AvailableRoles = roles
                                    .Select(role => new SelectListItem
                                    {
                                        Value = role,
                                        Text = role

                                    })
                                    .ToList()
                });
            }
            return result;
        }


        public async Task<bool> UpdateUserRoleAsync(string userId, string roleName)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                _logger.LogWarning("Role update failed. User {UserId} was not found", userId);
                return false;
            }
            if( !await _roleManager.RoleExistsAsync(roleName))
            {
                _logger.LogWarning("Role update failed. Role {RoleName} does not exist.",roleName);
                return false;
            }
            var currentRoles = await _userManager.GetRolesAsync(user);
            if(currentRoles.Contains(roleName))
            {
                return true;
            }
            if(currentRoles.Any())
            {
                var removeResult = await _userManager.RemoveFromRolesAsync(user, currentRoles);

                if (!removeResult.Succeeded)
                {
                    return false;
                }
            }
            var addresult = await _userManager.AddToRoleAsync(user, roleName);
            
            if(!addresult.Succeeded)
            {
                return false;
            }
            _logger.LogInformation("Role {RoleName} assigned to user {UserId}", roleName, userId);

            return true;
        }
    }
}
