using CustomerManagementSystemUI.Models.DTO;

namespace CustomerManagementSystemUI.Data.IRepository
{
    public interface IRoleModulePermissionRepository
    {
        Task<string> GetByRoleAsync(int roleId);

        Task<string> SaveAsync(RolePermissionSaveDto dto);

        Task<string> SaveBulkAsync(RolePermissionBulkDto dto);
        Task<string> GetModuleTreeAsync();

    }

}
