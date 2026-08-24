using SmartServiceDesk.Models.ViewModels;

namespace SmartServiceDesk.Services.Interfaces
{
    public interface IUserManagementService
    {
        Task<List<UserManagementViewModel>> GetUsersAysnc();

        Task<bool> UpdateUserRoleAsync(String userId, string roleName);
    }
}
