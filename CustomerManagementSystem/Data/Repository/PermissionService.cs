using CustomerManagementSystemAPI.Data.IRepository;
using CustomerManagementSystemAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace CustomerManagementSystemAPI.Data.Repository
{
    public class PermissionService : IPermissionService
    {
        private readonly ManagementSystemDbContext _context;

        public PermissionService(
            ManagementSystemDbContext context)
        {
            _context = context;
        }

        public async Task<bool> HasPermissionAsync( int userId, string routeUrl)
        {
            var employeeCode = await _context.Employees
                .Where(e =>
                    e.FkUserId == userId &&
                    e.IsActive &&
                    !e.IsDeleted)
                .Select(e => e.EmployeeCode)
                .FirstOrDefaultAsync();

            if (string.IsNullOrEmpty(employeeCode))
                return false;

            var subModule = await _context.SubModules
            .Where(x =>
                x.IsActive &&
                x.RouteUrl != null &&
                x.RouteUrl.ToLower() == routeUrl.ToLower())
            .Select(x => new
            {
                x.SubModuleId,
                x.FkModuleId
            })
            .FirstOrDefaultAsync();

            if (subModule == null)
                return false;


            var userPermission =
                await _context.UserModulePermissions
                    .Where(x =>
                        x.FkEmployeeCode == employeeCode &&
                        x.FkModuleId == subModule.FkModuleId &&
                        x.FkSubModuleId == subModule.SubModuleId)
                    .Select(x => (bool?)x.IsAssigned)
                    .FirstOrDefaultAsync();


            if (userPermission.HasValue)
                return userPermission.Value;

            var roleIds = await _context.UserRoles
                .Where(x => x.FkUserId == userId)
                .Select(x => x.FkRoleId)
                .ToListAsync();

            var result=  await _context.RoleModulePermissions
            .AnyAsync(x =>
                roleIds.Contains(x.FkRoleId) &&
                x.FkModuleId == subModule.FkModuleId &&
                x.FkSubModuleId == subModule.SubModuleId &&
                x.IsAssigned);

            return result;
        }

        private static string ConvertApiRouteToPermissionRoute(
    string apiRoute)
        {
            apiRoute = NormalizeRoute(apiRoute);

            if (apiRoute.StartsWith("api/",
                StringComparison.OrdinalIgnoreCase))
            {
                apiRoute = apiRoute.Substring(4);
            }

            return NormalizeRoute("/" + apiRoute);
        }
        private static string NormalizeRoute(string route)
        {
            route = route.Trim();

            route = route.Split('?')[0];

            route = route.TrimStart('/');

            route = route.TrimEnd('/');

            return route;
        }
    }
}
