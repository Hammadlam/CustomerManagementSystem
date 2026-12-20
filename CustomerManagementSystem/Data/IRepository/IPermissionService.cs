namespace CustomerManagementSystemAPI.Data.IRepository
{
    public interface IPermissionService
    {
        Task<bool> HasPermissionAsync(int userId, string routeUrl);
    }
}
