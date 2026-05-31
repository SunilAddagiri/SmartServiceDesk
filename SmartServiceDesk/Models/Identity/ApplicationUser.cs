using Microsoft.AspNetCore.Identity;
namespace SmartServiceDesk.Models.Identity
{
    public class ApplicationUser : IdentityUser 
    {
        public string FullName { get; set; } = string.Empty;
        public int? DepartmentId { get; set; }
        public bool IsActive { get; set; } = true;

    }
}
