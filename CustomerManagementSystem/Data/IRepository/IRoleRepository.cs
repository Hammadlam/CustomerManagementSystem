using CustomerManagementSystemAPI.Models;
using CustomerManagementSystemAPI.Models.DTO;

namespace CustomerManagementSystemAPI.Data.IRepository
{
    public interface IRoleRepository
    {
        //Task<IEnumerable<RoleDto>> GetAllAsync();
        Task<List<RoleDto>> GetAllAsync();
    }

}
