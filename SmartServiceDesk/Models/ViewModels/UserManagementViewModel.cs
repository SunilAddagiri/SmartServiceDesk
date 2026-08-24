using Microsoft.AspNetCore.Mvc.Rendering;

namespace SmartServiceDesk.Models.ViewModels
{
    public class UserManagementViewModel
    {
        public string UserId { get; set; } = string.Empty;

        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string CurrentRole { get; set; } = string.Empty;
        public string? SelectedRole { get; set; }
        public List<SelectListItem> AvailableRoles { get; set; } = new();
    }
}
