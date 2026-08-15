using CustomerManagementSystemUI.Models.DTO;


namespace CustomerManagementSystemUI.Data.IRepository
{
    public interface IUserPermissionRepository
    {
        //Task<List<UserMenuDto>> GetUserMenuAsync();
        Task<string> GetAllPermissionsAsync();

        Task<string> GetMenuAsync(int userId);

        Task<string> AssignPermissionAsync(object dto);

        Task<string> RemovePermissionAsync(int id);
    }
}