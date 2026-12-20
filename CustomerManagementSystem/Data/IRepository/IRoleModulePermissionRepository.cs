using CustomerManagementSystemAPI.Models;
using CustomerManagementSystemAPI.Models.DTO;

namespace CustomerManagementSystemAPI.Data.IRepository
{
    public interface IRoleModulePermissionRepository
    {
        Task<List<RolePermissionDto>> GetByRoleIdAsync(int roleId);

        Task<bool> SaveAsync(RolePermissionSaveDto dto);

        Task<bool> SaveBulkAsync(RolePermissionBulkDto dto);


    }

}
