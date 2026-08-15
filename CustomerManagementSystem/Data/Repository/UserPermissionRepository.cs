using CustomerManagementSystemAPI.Data.IRepository;
using CustomerManagementSystemAPI.Models;
using CustomerManagementSystemAPI.Models.DTO;
using Microsoft.EntityFrameworkCore;

namespace CustomerManagementSystemAPI.Data.Repository
{
    public class UserPermissionRepository : IUserPermissionRepository
    {
        private readonly ManagementSystemDbContext _context;

        public UserPermissionRepository(ManagementSystemDbContext context)
        {
            _context = context;
        }

        //GET ALL
        public async Task<List<UserPermissionDto>> GetAllPermissionsAsync()
        {

            var GetAllPermissions = await _context.UserModulePermissions

                .Include(x => x.FkEmployeeCodeNavigation)
                .Include(x => x.FkModule)
                .Include(x => x.FkSubModule)

                .Select(x => new UserPermissionDto
                {
                    PermissionId = x.PermissionId,

                    FkEmployeeCode = x.FkEmployeeCode,

                    UserName =
                        x.FkEmployeeCodeNavigation.FullName,

                    FkModuleId = x.FkModuleId,

                    ModuleName =
                        x.FkModule.ModuleName,

                    FkSubModuleId =
                        x.FkSubModuleId,

                    SubModuleName =
                        x.FkSubModule.SubModuleName,

                    RouteUrl =
                        x.FkSubModule.RouteUrl,

                    IsAssigned =
                        x.IsAssigned
                })

                .ToListAsync();

            return GetAllPermissions;
        }

        #region Commented Old GET ALL
        //public async Task<List<UserPermissionDto>> GetAllPermissionsAsync()
        //{
        //    return await _context.UserModulePermissions

        //        .Include(x => x.FkEmployeeCodeNavigation)
        //        .Include(x => x.FkModule)
        //        .Include(x => x.FkSubModule)

        //        .Select(x => new UserPermissionDto
        //        {
        //            PermissionId = x.PermissionId,

        //            FkEmployeeCode = x.FkEmployeeCode,
        //            UserName = x.FkEmployeeCodeNavigation.FullName,

        //            FkModuleId = x.FkModuleId,
        //            ModuleName = x.FkModule.ModuleName,

        //            FkSubModuleId = x.FkSubModuleId,
        //            SubModuleName = x.FkSubModule.SubModuleName,

        //            RouteUrl = x.FkSubModule.RouteUrl,

        //            IsAssigned = x.IsAssigned
        //        })

        //        .ToListAsync();
        //}
        #endregion
        // ASSIGN
        public async Task<bool> AssignPermissionAsync(AssignPermissionDto dto)
        {
            bool exists = await _context.UserModulePermissions
                .AnyAsync(x =>
                    x.FkEmployeeCode == dto.FkEmployeeCode &&
                    x.FkModuleId == dto.ModuleId &&
                    x.FkSubModuleId == dto.SubModuleId);

            if (exists)
                return false;


            await _context.UserModulePermissions.AddAsync(
                new UserModulePermission
                {
                    FkEmployeeCode = dto.FkEmployeeCode,

                    FkModuleId = dto.ModuleId,

                    FkSubModuleId = dto.SubModuleId,

                    IsAssigned = true,

                    AssignedAt = DateTime.Now
                });


            return await _context.SaveChangesAsync() > 0;
        }
        // REMOVE
        public async Task<bool> RemovePermissionAsync(int permissionId)
        {
            var data = await _context.UserModulePermissions
                .FindAsync(permissionId);

            if (data == null)
                return false;

            _context.UserModulePermissions.Remove(data);

            return await _context.SaveChangesAsync() > 0;
        }
        #region DYNAMIC SIDEBAR
        public async Task<List<UserMenuDto>> GetUserMenuAsync(int userId)
        {
            // Find  Current user EmployeeCode
            var employeeCode = await _context.Employees
                .Where(e =>
                    e.FkUserId == userId &&
                    e.IsActive &&
                    !e.IsDeleted)
                .Select(e => e.EmployeeCode)
                .FirstOrDefaultAsync();

            if (string.IsNullOrEmpty(employeeCode))
            {
                return new List<UserMenuDto>();
            }


            // Fetch the current employee assigned permissios.
            var permissions = await _context.UserModulePermissions

                .Include(x => x.FkModule)
                .Include(x => x.FkSubModule)

                .Where(x =>
                    x.FkEmployeeCode == employeeCode &&
                    x.IsAssigned &&
                    x.FkModule.IsActive &&
                    x.FkSubModule.IsActive)

                .OrderBy(x => x.FkModule.DisplayOrder)
                .ThenBy(x => x.FkSubModule.DisplayOrder)

                .ToListAsync();


            // Step 3: Module-wise grouping
            var menu = permissions

                .GroupBy(x => new
                {
                    x.FkModuleId,
                    x.FkModule.ModuleName,
                    x.FkModule.IconClass,
                    x.FkModule.DisplayOrder
                })

                .Select(g => new UserMenuDto
                {
                    ModuleId = g.Key.FkModuleId,

                    ModuleName = g.Key.ModuleName,

                    ModuleIcon = g.Key.IconClass,

                    SubModules = g
                        .Select(s => new SubMenuDto
                        {
                            SubModuleId = s.FkSubModuleId,

                            SubModuleName =
                                s.FkSubModule.SubModuleName,

                            RouteUrl =
                                s.FkSubModule.RouteUrl,

                            IconClass =
                                s.FkSubModule.IconClass
                        })
                        .GroupBy(x => x.SubModuleId)
                        .Select(x => x.First())
                        .ToList()
                })

                .ToList();

            return menu;
        }
        #endregion

        #region Commented Old DYNAMIC SIDEBAR
        //public async Task<List<UserMenuDto>> GetUserMenuAsync(int userId)
        //{
        //    var permissions = await _context.UserModulePermissions

        //        .Include(x => x.FkModule)
        //        .Include(x => x.FkSubModule)

        //        //.Where(x =>
        //        //    x.FkUserId == userId &&
        //        //    x.IsAssigned) 

        //        .ToListAsync();

        //    var menu = permissions

        //        .GroupBy(x => new
        //        {
        //            x.FkModuleId,
        //            x.FkModule.ModuleName,
        //            x.FkModule.IconClass
        //        })

        //        .Select(g => new UserMenuDto
        //        {
        //            ModuleId = g.Key.FkModuleId,

        //            ModuleName = g.Key.ModuleName,

        //            ModuleIcon = g.Key.IconClass,

        //            SubModules = g.Select(s => new SubMenuDto
        //            {
        //                SubModuleId = s.FkSubModuleId,

        //                SubModuleName = s.FkSubModule.SubModuleName,

        //                RouteUrl = s.FkSubModule.RouteUrl,

        //                IconClass = s.FkSubModule.IconClass

        //            }).ToList()
        //        })

        //        .ToList();

        //    return menu;
        //}
        #endregion
    }
}
