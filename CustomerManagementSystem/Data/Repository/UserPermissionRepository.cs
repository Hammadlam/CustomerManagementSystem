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
            if (string.IsNullOrWhiteSpace(dto.FkEmployeeCode))
                return false;

            var existing = await _context.UserModulePermissions
                .FirstOrDefaultAsync(x =>
                    x.FkEmployeeCode == dto.FkEmployeeCode &&
                    x.FkModuleId == dto.ModuleId &&
                    x.FkSubModuleId == dto.SubModuleId);

            if (existing == null)
            {
                var permission = new UserModulePermission
                {
                    FkEmployeeCode = dto.FkEmployeeCode,
                    FkModuleId = dto.ModuleId,
                    FkSubModuleId = dto.SubModuleId,
                    IsAssigned = dto.IsAssigned,
                    AssignedAt = DateTime.Now
                };

                await _context.UserModulePermissions.AddAsync(permission);
            }
            else
            {
                existing.IsAssigned = dto.IsAssigned;
                existing.AssignedAt = DateTime.Now;
            }

            return await _context.SaveChangesAsync() > 0;
        }

        //public async Task<bool> AssignPermissionAsync(AssignPermissionDto dto)
        //{
        //    bool exists = await _context.UserModulePermissions
        //        .AnyAsync(x =>
        //            x.FkEmployeeCode == dto.FkEmployeeCode &&
        //            x.FkModuleId == dto.ModuleId &&
        //            x.FkSubModuleId == dto.SubModuleId);

        //    if (exists)
        //        return false;


        //    await _context.UserModulePermissions.AddAsync(
        //        new UserModulePermission
        //        {
        //            FkEmployeeCode = dto.FkEmployeeCode,

        //            FkModuleId = dto.ModuleId,

        //            FkSubModuleId = dto.SubModuleId,

        //            IsAssigned = true,

        //            AssignedAt = DateTime.Now
        //        });


        //    return await _context.SaveChangesAsync() > 0;
        //}

        #region REMOVE
        public async Task<bool> RemovePermissionAsync(int permissionId)
        {
            var data = await _context.UserModulePermissions
                .FindAsync(permissionId);

            if (data == null)
                return false;

            _context.UserModulePermissions.Remove(data);

            return await _context.SaveChangesAsync() > 0;
        }
        #endregion

        #region DYNAMIC SIDEBAR

        public async Task<List<UserMenuDto>> GetUserMenuAsync(int userId)
        {
            var employee = await _context.Employees
                .Where(e =>
                    e.FkUserId == userId &&
                    e.IsActive &&
                    !e.IsDeleted)
                .Select(e => new
                {
                    e.EmployeeCode
                })
                .FirstOrDefaultAsync();

            if (employee == null)
                return new List<UserMenuDto>();

            var roleIds = await _context.UserRoles
                .Where(x => x.FkUserId == userId)
                .Select(x => x.FkRoleId)
                .ToListAsync();

            var rolePermissions = await _context.RoleModulePermissions
                .Where(x =>
                    roleIds.Contains(x.FkRoleId) &&
                    x.IsAssigned)

                .Select(x => new
                {
                    x.FkModuleId,
                    x.FkSubModuleId
                })
                .ToListAsync();

            var userPermissions = await _context.UserModulePermissions
                .Where(x =>
                    x.FkEmployeeCode == employee.EmployeeCode)
                .Select(x => new
                {
                    x.FkModuleId,
                    x.FkSubModuleId,
                    x.IsAssigned
                })
                .ToListAsync();

            var allSubModules = await _context.SubModules
                .Include(x => x.FkModule)
                .Where(x =>
                    x.IsActive &&
                    x.FkModule.IsActive)
                .OrderBy(x => x.FkModule.DisplayOrder)
                .ThenBy(x => x.DisplayOrder)
                .ToListAsync();

            var effectivePermissions = new List<(int ModuleId, int SubModuleId)>();

            foreach (var subModule in allSubModules)
            {
                var userPermission = userPermissions.FirstOrDefault(x =>
                    x.FkModuleId == subModule.FkModuleId &&
                    x.FkSubModuleId == subModule.SubModuleId);

                // User-specific override exists
                if (userPermission != null)
                {
                    if (userPermission.IsAssigned)
                    {
                        effectivePermissions.Add((
                            subModule.FkModuleId,
                            subModule.SubModuleId));
                    }

                    continue;
                }

                // Otherwise inherit role permission
                var roleAllowed = rolePermissions.Any(x =>
                    x.FkModuleId == subModule.FkModuleId &&
                    x.FkSubModuleId == subModule.SubModuleId);

                if (roleAllowed)
                {
                    effectivePermissions.Add((
                        subModule.FkModuleId,
                        subModule.SubModuleId));
                }
            }

            var menu = allSubModules
                .Where(x => effectivePermissions.Any(p =>
                    p.ModuleId == x.FkModuleId &&
                    p.SubModuleId == x.SubModuleId))
                .GroupBy(x => new
                {
                    x.FkModuleId,
                    x.FkModule.ModuleName,
                    x.FkModule.IconClass,
                    x.FkModule.DisplayOrder
                })
                .OrderBy(g => g.Key.DisplayOrder)
                .Select(g => new UserMenuDto
                {
                    ModuleId = g.Key.FkModuleId,
                    ModuleName = g.Key.ModuleName,
                    ModuleIcon = g.Key.IconClass,

                    SubModules = g
                        .OrderBy(x => x.DisplayOrder)
                        .Select(x => new SubMenuDto
                        {
                            SubModuleId = x.SubModuleId,
                            SubModuleName = x.SubModuleName,
                            RouteUrl = x.RouteUrl,
                            IconClass = x.IconClass
                        })
                        .ToList()
                })
                .ToList();

            return menu;
        }

        //public async Task<List<UserMenuDto>> GetUserMenuAsync(int userId)
        //{
        //    // Find  Current user EmployeeCode
        //    var employeeCode = await _context.Employees
        //        .Where(e =>
        //            e.FkUserId == userId &&
        //            e.IsActive &&
        //            !e.IsDeleted)
        //        .Select(e => e.EmployeeCode)
        //        .FirstOrDefaultAsync();

        //    if (string.IsNullOrEmpty(employeeCode))
        //    {
        //        return new List<UserMenuDto>();
        //    }


        //    // Fetch the current employee assigned permissios.
        //    var permissions = await _context.UserModulePermissions

        //        .Include(x => x.FkModule)
        //        .Include(x => x.FkSubModule)

        //        .Where(x =>
        //            x.FkEmployeeCode == employeeCode &&
        //            x.IsAssigned &&
        //            x.FkModule.IsActive &&
        //            x.FkSubModule.IsActive)

        //        .OrderBy(x => x.FkModule.DisplayOrder)
        //        .ThenBy(x => x.FkSubModule.DisplayOrder)

        //        .ToListAsync();


        //    // Step 3: Module-wise grouping
        //    var menu = permissions

        //        .GroupBy(x => new
        //        {
        //            x.FkModuleId,
        //            x.FkModule.ModuleName,
        //            x.FkModule.IconClass,
        //            x.FkModule.DisplayOrder
        //        })

        //        .Select(g => new UserMenuDto
        //        {
        //            ModuleId = g.Key.FkModuleId,

        //            ModuleName = g.Key.ModuleName,

        //            ModuleIcon = g.Key.IconClass,

        //            SubModules = g
        //                .Select(s => new SubMenuDto
        //                {
        //                    SubModuleId = s.FkSubModuleId,

        //                    SubModuleName =
        //                        s.FkSubModule.SubModuleName,

        //                    RouteUrl =
        //                        s.FkSubModule.RouteUrl,

        //                    IconClass =
        //                        s.FkSubModule.IconClass
        //                })
        //                .GroupBy(x => x.SubModuleId)
        //                .Select(x => x.First())
        //                .ToList()
        //        })

        //        .ToList();

        //    return menu;
        //}

        #endregion


        //public async Task<List<ModulePermissionTreeDto>> GetModuleTreeAsync()
        //{
        //    var modules = await _context.Modules
        //        .Where(x => x.IsActive)
        //        .OrderBy(x => x.DisplayOrder)
        //        .Select(x => new ModulePermissionTreeDto
        //        {
        //            ModuleId = x.ModuleId,
        //            ModuleName = x.ModuleName,
        //            ModuleIcon = x.IconClass,

        //            SubModules = x.SubModules
        //                .Where(s => s.IsActive)
        //                .OrderBy(s => s.DisplayOrder)
        //                .Select(s => new SubModulePermissionDto
        //                {
        //                    SubModuleId = s.SubModuleId,
        //                    SubModuleName = s.SubModuleName,
        //                    RouteUrl = s.RouteUrl,
        //                    IconClass = s.IconClass
        //                })
        //                .ToList()
        //        })
        //        .ToListAsync();

        //    return modules;
        //}

        #region GetByUserIdAsync
        public async Task<List<UserModulePermissionDto>>  GetByUserIdAsync(int userId)
        {
            var employeeCode =
                await _context.Employees
                    .Where(e =>
                        e.FkUserId == userId &&
                        e.IsActive &&
                        !e.IsDeleted)
                    .Select(e => e.EmployeeCode)
                    .FirstOrDefaultAsync();

            if (string.IsNullOrWhiteSpace(employeeCode))
                return new List<UserModulePermissionDto>();

            return await _context.UserModulePermissions
                .Where(x =>
                    x.FkEmployeeCode == employeeCode)
                .Select(x => new UserModulePermissionDto
                {
                    PermissionId = x.PermissionId,
                    FkEmployeeCode = x.FkEmployeeCode,
                    FkModuleId = x.FkModuleId,
                    FkSubModuleId = x.FkSubModuleId,
                    IsAssigned = x.IsAssigned,

                    AssignedAt =x.AssignedAt
                })
                .ToListAsync();
        }
        #endregion

        #region GetModuleTree

        public async Task<List<ModulePermissionTreeDto>> GetModuleTreeAsync()
        {
            var subModules = await _context.SubModules
                .Include(x => x.FkModule)
                .Where(x =>
                    x.IsActive &&
                    x.FkModule.IsActive)
                .OrderBy(x => x.FkModule.DisplayOrder)
                .ThenBy(x => x.DisplayOrder)
                .Select(x => new
                {
                    ModuleId = x.FkModuleId,

                    ModuleName = x.FkModule.ModuleName,

                    ModuleIcon = x.FkModule.IconClass,

                    ModuleDisplayOrder = x.FkModule.DisplayOrder,

                    SubModuleId = x.SubModuleId,

                    SubModuleName = x.SubModuleName,

                    RouteUrl = x.RouteUrl,

                    IconClass = x.IconClass,

                    SubModuleDisplayOrder = x.DisplayOrder
                })
                .ToListAsync();


            var result = subModules
                .GroupBy(x => new
                {
                    x.ModuleId,
                    x.ModuleName,
                    x.ModuleIcon,
                    x.ModuleDisplayOrder
                })
                .OrderBy(x => x.Key.ModuleDisplayOrder)
                .Select(x => new ModulePermissionTreeDto
                {
                    ModuleId = x.Key.ModuleId,

                    ModuleName = x.Key.ModuleName,

                    ModuleIcon = x.Key.ModuleIcon,

                    SubModules = x
                        .OrderBy(s => s.SubModuleDisplayOrder)
                        .Select(s => new SubModulePermissionDto
                        {
                            SubModuleId = s.SubModuleId,

                            SubModuleName = s.SubModuleName,

                            RouteUrl = s.RouteUrl,

                            IconClass = s.IconClass
                        })
                        .ToList()
                })
                .ToList();

            return result;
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
