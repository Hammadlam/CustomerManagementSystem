using CustomerManagementSystemUI.Models.DTO;


namespace CustomerManagementSystemUI.Data.IRepository
{
    public interface IUserPermissionRepository
    {
        Task<string> GetByUserAsync(int userId);
        Task<string> GetAllPermissionsAsync();

        Task<string> GetMenuAsync(int userId);

        Task<string> AssignPermissionAsync(object dto);

        Task<string> RemovePermissionAsync(int id);
        Task<string> GetModuleTreeAsync();
    }
}