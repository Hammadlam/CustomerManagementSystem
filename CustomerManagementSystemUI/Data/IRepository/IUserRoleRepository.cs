using CustomerManagementSystemUI.Models.DTO;

namespace CustomerManagementSystemUI.Data.IRepository
{
    public interface IUserRoleRepository
    {
        Task<List<UserListDto>> GetAllUsersWithRolesAsync();
        //Task<IEnumerable<EmployeeListDto>> GetAllEmployeesAsync();

        Task<List<UserRoleDto>> GetAllAsync();

        Task<List<UserRoleDto>> GetByUserIdAsync(int userId);

        Task<List<RoleDto>> GetRolesAsync();

        Task<bool> AssignRoleAsync(AssignRoleDto dto);

        Task<bool> RemoveRoleAsync(int userRoleId);
        //Task<int?> GetUserClientIdAsync(int userId);
        Task<UserClientDto?> GetUserClientAsync(int userId);

        Task<List<UserListDto>> GetAdminDashboardDataAsync(int userId);

        // Task<bool> UpdateAdminUserAsync(int adminUserId, AdminUpdateUserDto dto);

        Task<bool> UpdateAdminUserAsync(int adminUserId, AdminUpdateUserDto dto);
    }
}