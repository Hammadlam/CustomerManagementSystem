using CustomerManagementSystemAPI.Data.IRepository;
using CustomerManagementSystemAPI.Models;
using CustomerManagementSystemAPI.Models.DTO;
using Microsoft.EntityFrameworkCore;

namespace CustomerManagementSystemAPI.Data.Repository
{
    public class RoleModulePermissionRepository : IRoleModulePermissionRepository
    {
        private readonly ManagementSystemDbContext _context;

        public RoleModulePermissionRepository(ManagementSystemDbContext context)
        {
            _context = context;
        }

        #region GetByRoleIdAsync
        public async Task<List<RolePermissionDto>> GetByRoleIdAsync(int roleId)
        {
            
            var GetByRoleId = await _context.RoleModulePermissions
                .Where(x => x.FkRoleId == roleId)
                .Select(x => new RolePermissionDto
                {
                    PermissionId = x.PermissionId,
                    RoleId = x.FkRoleId,
                    ModuleId = x.FkModuleId,
                    SubModuleId = x.FkSubModuleId,
                    IsAssigned = x.IsAssigned
                })
                .ToListAsync();
            return GetByRoleId;

        }

        #endregion

        #region SaveAsync

        public async Task<bool> SaveAsync(RolePermissionSaveDto dto)
        {
            var existing = await _context.RoleModulePermissions
                .FirstOrDefaultAsync(x =>
                    x.FkRoleId == dto.RoleId &&
                    x.FkModuleId == dto.ModuleId &&
                    x.FkSubModuleId == dto.SubModuleId);

            if (existing == null)
            {
                existing = new RoleModulePermission
                {
                    FkRoleId = dto.RoleId,
                    FkModuleId = dto.ModuleId,
                    FkSubModuleId = dto.SubModuleId,
                    IsAssigned = dto.IsAssigned,
                    AssignedAt = DateTime.UtcNow
                };

                await _context.RoleModulePermissions.AddAsync(existing);
            }
            else
            {
                existing.IsAssigned = dto.IsAssigned;
                existing.AssignedAt = DateTime.UtcNow;
            }

            return await _context.SaveChangesAsync() > 0;
        }
        #endregion

        #region SaveBulkAsync
        public async Task<bool> SaveBulkAsync( RolePermissionBulkDto dto)
        {
            if (dto == null || dto.RoleId <= 0)
                return false;

            // -------------------------------------------------
            // Current records already saved for this role
            // -------------------------------------------------

            var existingPermissions =
                await _context.RoleModulePermissions
                    .Where(x => x.FkRoleId == dto.RoleId)
                    .ToListAsync();


            // -------------------------------------------------
            // Current selected permissions from UI
            // Only IsAssigned = true matters
            // -------------------------------------------------

            var selectedPermissions =
                (dto.Permissions ?? new List<RolePermissionSaveDto>())
                .Where(x => x.IsAssigned)
                .GroupBy(x => new
                {
                    x.ModuleId,
                    x.SubModuleId
                })
                .Select(x => x.First())
                .ToList();


            // -------------------------------------------------
            // Delete old permissions that are no longer selected
            // -------------------------------------------------

            var permissionsToDelete =
                existingPermissions
                    .Where(existing =>
                        !selectedPermissions.Any(selected =>
                            selected.ModuleId ==
                                existing.FkModuleId
                            &&
                            selected.SubModuleId ==
                                existing.FkSubModuleId
                        )
                    )
                    .ToList();


            if (permissionsToDelete.Any())
            {
                _context.RoleModulePermissions
                    .RemoveRange(permissionsToDelete);
            }


            // -------------------------------------------------
            // Add newly selected permissions
            // -------------------------------------------------

            foreach (var selected in selectedPermissions)
            {
                var existing =
                    existingPermissions.FirstOrDefault(x =>
                        x.FkModuleId == selected.ModuleId &&
                        x.FkSubModuleId ==
                            selected.SubModuleId);

                if (existing == null)
                {
                    await _context.RoleModulePermissions.AddAsync(
                        new RoleModulePermission
                        {
                            FkRoleId = dto.RoleId,

                            FkModuleId =
                                selected.ModuleId,

                            FkSubModuleId =
                                selected.SubModuleId,

                            IsAssigned = true,

                            AssignedAt =
                                DateTime.UtcNow
                        });
                }
                else
                {
                    existing.IsAssigned = true;

                    existing.AssignedAt =
                        DateTime.UtcNow;
                }
            }


            // -------------------------------------------------
            // Save complete state
            // -------------------------------------------------

            await _context.SaveChangesAsync();

            return true;
        }

        //public async Task<bool> SaveBulkAsync(RolePermissionBulkDto dto)
        //{
        //    var existingPermissions = await _context.RoleModulePermissions
        //        .Where(x => x.FkRoleId == dto.RoleId)
        //        .ToListAsync();

        //    foreach (var permission in dto.Permissions)
        //    {
        //        var existing = existingPermissions.FirstOrDefault(x =>
        //            x.FkModuleId == permission.ModuleId &&
        //            x.FkSubModuleId == permission.SubModuleId);

        //        if (existing == null)
        //        {
        //            existing = new RoleModulePermission
        //            {
        //                FkRoleId = dto.RoleId,
        //                FkModuleId = permission.ModuleId,
        //                FkSubModuleId = permission.SubModuleId,
        //                IsAssigned = permission.IsAssigned,
        //                AssignedAt = DateTime.UtcNow
        //            };

        //            await _context.RoleModulePermissions.AddAsync(existing);
        //        }
        //        else
        //        {
        //            existing.IsAssigned = permission.IsAssigned;
        //            existing.AssignedAt = DateTime.UtcNow;
        //        }
        //    }

        //    return await _context.SaveChangesAsync() > 0;
        //}
        #endregion
    }

}
