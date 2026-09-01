using CustomerManagementSystemAPI.Models;
using CustomerManagementSystemAPI.Models.DTO;

namespace CustomerManagementSystemAPI.Data.IRepository
{
    public interface IUserRoleRepository
    {
        Task<IEnumerable<UserRoleDto>> GetAllAsync();
        Task<IEnumerable<UserRoleDto>> GetByUserIdAsync(int userId);
        Task<bool> AssignRoleAsync(AssignRoleDto dto);
        Task<bool> RemoveRoleAsync(int userRoleId);
        Task<List<UserListDto>> GetAllUsersWithRolesAsync();
        Task<int?> GetUserClientIdAsync(int userId);

        Task<List<UserListDto>> GetAdminDashboardDataAsync(int userId);
        //Task<IEnumerable<EmployeeListDto>> GetAllEmployeesAsync();
        Task<bool> UpdateAdminUserAsync(int adminUserId, AdminUpdateUserDto dto);
    }

}
