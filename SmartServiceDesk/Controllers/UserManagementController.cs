using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartServiceDesk.Constants;
using SmartServiceDesk.Services.Interfaces;

namespace SmartServiceDesk.Controllers
{
    [Authorize(Roles = AppRoles.Admin)]
    public class UserManagementController : Controller
    {
        private readonly IUserManagementService _userManagementService;
        public UserManagementController(IUserManagementService userManagementService)   
        {
            _userManagementService = userManagementService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var users = await _userManagementService.GetUsersAysnc();
            return View(users);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateRole( string userId, string roleName)
        {
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            // Check if currentUserid = userId meaning to check admin is trying to remove his own access.
            if(currentUserId == userId && roleName != AppRoles.Admin)
            {
                TempData["ErrorMessage"] = "You cannot remove your own Admin Role";
                return RedirectToAction(nameof(Index));
            }

            if (string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(roleName))
            {
                TempData["ErrorMessage"] = "User and role are required.";
                return RedirectToAction(nameof(Index));
            }
            var updated = await _userManagementService.UpdateUserRoleAsync(userId, roleName);
            TempData[updated ? "SuccessMessage" :"ErrorMessage"] = 
                updated ?"User role updated succsessfully." : "Unable to update user role.";
            return RedirectToAction(nameof(Index));
        }
    }
}
