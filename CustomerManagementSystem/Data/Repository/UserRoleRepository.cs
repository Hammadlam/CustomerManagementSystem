using CustomerManagementSystemAPI.Data.IRepository;
using CustomerManagementSystemAPI.Models;
using CustomerManagementSystemAPI.Models.DTO;
using Microsoft.EntityFrameworkCore;

namespace CustomerManagementSystemAPI.Data.Repository
{
    public class UserRoleRepository : IUserRoleRepository
    {
        private readonly ManagementSystemDbContext _context;
        public UserRoleRepository(ManagementSystemDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<UserRoleDto>> GetAllAsync()
        {
            var user_roles = await _context.UserRoles
               .Include(ur => ur.FkUser).ThenInclude(u => u.FkClient)
               .Include(ur => ur.FkRole)
               .Select(ur => new UserRoleDto
               {
                   UserRoleId = ur.UserRoleId,
                   FkUserId = ur.FkUserId,
                   UserName = ur.FkUser.UserName,
                   UserEmail = ur.FkUser.UserEmail,
                   FkRoleId = ur.FkRoleId,
                   RoleName = ur.FkRole.RoleName
               }).ToListAsync();

            return user_roles;
        }

        public async Task<IEnumerable<UserRoleDto>> GetByUserIdAsync(int userId) =>
            await _context.UserRoles
                .Where(ur => ur.FkUserId == userId)
                .Include(ur => ur.FkRole)
                .Select(ur => new UserRoleDto
                {
                    UserRoleId = ur.UserRoleId,
                    FkUserId = ur.FkUserId,
                    FkRoleId = ur.FkRoleId,
                    RoleName = ur.FkRole.RoleName
                }).ToListAsync();

        #region AssignRole
        public async Task<bool> AssignRoleAsync(AssignRoleDto dto)
        {   // USER CHECK
            var user = await _context.Users
                .FirstOrDefaultAsync(u =>
                    u.UserId == dto.UserId);

            if (user == null)
                return false;

            if (dto.ClientId.HasValue)
            {
                user.FkClientId = dto.ClientId.Value;
            }

            // ROLE INSERT / UPDATE
            var existingRole = await _context.UserRoles

                .FirstOrDefaultAsync(ur =>
                    ur.FkUserId == dto.UserId);


            if (existingRole != null)
            {
                // Same role
                if (existingRole.FkRoleId != dto.RoleId)
                {
                    existingRole.FkRoleId = dto.RoleId;
                }
            }
            else
            {
                // No role -> INSERT
                    await _context.UserRoles.AddAsync(new UserRole
                    {FkUserId = dto.UserId,FkRoleId = dto.RoleId });
            }

             // CLIENT INSERT / UPDATE

            if (dto.ClientId.HasValue)
            {
                user.FkClientId = dto.ClientId.Value;
            }
             // SAVE
           return await _context.SaveChangesAsync() > 0;
        }
        #endregion

        #region GetAdminDashboardData
        public async Task<List<UserListDto>> GetAdminDashboardDataAsync(int userId)
        {
            var clientId = await _context.Users
                .Where(u => u.UserId == userId)
                .Select(u => u.FkClientId)
                .FirstOrDefaultAsync();

            if (!clientId.HasValue)
                return new List<UserListDto>();

            var result = await _context.Users

                .Where(u =>
                    u.FkClientId == clientId &&
                    u.IsSuperAdmin != true
                )

                .Include(u => u.UserRoles)
                    .ThenInclude(ur => ur.FkRole)

                .Include(u => u.FkClient)

                .Select(u => new UserListDto
                {
                    UserId = u.UserId,

                    UserName = u.UserName,

                    UserEmail = u.UserEmail,

                    IsActive = u.IsActive ?? false,

                    clientName = u.FkClient != null
                        ? u.FkClient.ClientName
                        : "N/A",

                    Roles = u.UserRoles
                        .Select(ur => new UserRoleDto
                        {
                            UserRoleId = ur.UserRoleId,
                            RoleId = ur.FkRoleId,
                            RoleName = ur.FkRole.RoleName
                        })
                        .ToList()
                })

                .ToListAsync();

            return result;
        }
        #endregion

        #region Commented Old UpdateAdminUserAsync
        //public async Task<bool> UpdateAdminUserAsync(int adminUserId, AdminUpdateUserDto dto)
        //{
        //    // Logged-in Admin ka client
        //    var adminClientId = await _context.Users

        //        .Where(u => u.UserId == adminUserId)

        //        .Select(u => u.FkClientId)

        //        .FirstOrDefaultAsync();


        //    if (!adminClientId.HasValue)
        //        return false;


        //    // Target user
        //    var user = await _context.Users

        //        .FirstOrDefaultAsync(u =>
        //            u.UserId == dto.UserId);


        //    if (user == null)
        //        return false;

        //    if (user.FkClientId != adminClientId)
        //        return false;

        //    if (user.IsSuperAdmin == true)
        //        return false;


        //    // USER TABLE
        //    user.UserName = dto.UserName;

        //    user.UserEmail = dto.UserEmail;

        //    //user.IsActive = dto.IsActive;


        //    // ROLE
        //    var existingRole = await _context.UserRoles

        //        .FirstOrDefaultAsync(ur =>
        //            ur.FkUserId == dto.UserId);


        //    if (dto.RoleId.HasValue)
        //    {
        //        // Optional: prevent Admin assigning SuperAdmin role
        //        var role = await _context.Roles
        //            .FirstOrDefaultAsync(r =>
        //                r.RoleId == dto.RoleId.Value);

        //        if (role == null)
        //            return false;

        //        if (role.RoleName == "SuperAdmin")
        //            return false;


        //        if (existingRole != null)
        //        {
        //            existingRole.FkRoleId =
        //                dto.RoleId.Value;
        //        }
        //        else
        //        {
        //            await _context.UserRoles.AddAsync(
        //                new UserRole
        //                {
        //                    FkUserId = dto.UserId,
        //                    FkRoleId = dto.RoleId.Value
        //                });
        //        }
        //    }
        //    else
        //    {
        //        if (existingRole != null)
        //        {
        //            _context.UserRoles.Remove(existingRole);
        //        }
        //    }


        //    return await _context.SaveChangesAsync() > 0;
        //}

        #endregion

        #region UpdateAdminUserAsync
        public async Task<bool> UpdateAdminUserAsync(int adminUserId,AdminUpdateUserDto dto)
        {
            var adminClientId = await _context.Users

                .Where(u => u.UserId == adminUserId)

                .Select(u => u.FkClientId)

                .FirstOrDefaultAsync();


            if (!adminClientId.HasValue)
                return false;


            var user = await _context.Users

                .FirstOrDefaultAsync(u =>
                    u.UserId == dto.UserId);


            if (user == null)
                return false;

            if (user.FkClientId != adminClientId)
                return false;


            if (user.IsSuperAdmin == true)
                return false;

            // USER UPDATE
            user.UserName = dto.UserName;

            user.UserEmail = dto.UserEmail;

            user.IsActive = dto.IsActive;



            return await _context.SaveChangesAsync() > 0;
        }
        #endregion

        #region GetUserClientId
        //public async Task<int?> GetUserClientIdAsync(int userId)
        //{
        //   var GetUserClientId = await _context.Users
        //        .Where(x => x.UserId == userId)
        //        .Select(x => x.FkClientId)
        //        .FirstOrDefaultAsync();

        //    return GetUserClientId;
        //}

        public async Task<int?> GetUserClientIdAsync(int userId)
        {
            var user = await _context.Users
                .Where(x => x.UserId == userId)
                .Select(x => new
                {
                    x.UserId,
                    x.FkClientId
                })
                .FirstOrDefaultAsync();

            if (user == null)
                return null;

            return user.FkClientId;
        }
        #endregion

        #region Commented AssignRole only Insert Logic
        //public async Task<bool> AssignRoleAsync(AssignRoleDto dto)
        //{
        //    // Duplicate check
        //    bool exists = await _context.UserRoles
        //        .AnyAsync(ur => ur.FkUserId == dto.UserId && ur.FkRoleId == dto.RoleId);
        //    if (exists) return false;

        //    await _context.UserRoles.AddAsync(new UserRole
        //    {
        //        FkUserId = dto.UserId,
        //        FkRoleId = dto.RoleId
        //    });
        //    return await _context.SaveChangesAsync() > 0;
        //}
        #endregion


        #region RemoveRole
        public async Task<bool> RemoveRoleAsync(int userRoleId)
        {
            var userRole = await _context.UserRoles .FirstOrDefaultAsync(x => x.UserRoleId == userRoleId);

            if (userRole == null)
                return false;

            _context.UserRoles.Remove(userRole);

            return await _context.SaveChangesAsync() > 0;
        }
        //public async Task<bool> RemoveRoleAsync(int userRoleId)
        //{
        //    var record = await _context.UserRoles.FindAsync(userRoleId);
        //    if (record == null) return false;
        //    _context.UserRoles.Remove(record);
        //    return await _context.SaveChangesAsync() > 0;
        //}

        #endregion

        #region Commented GetAllEmployees from Employees table
        //public async Task<IEnumerable<EmployeeListDto>> GetAllEmployeesAsync()
        //{
        //    var result = await _context.Employees
        //        .Include(e => e.FkDepartment)
        //        .Include(e => e.FkDesignation)
        //        .Include(e => e.FkUser)
        //            .ThenInclude(u => u.UserRoles)
        //                .ThenInclude(ur => ur.FkRole)
        //        .Where(e => !e.IsDeleted)
        //        .Select(e => new EmployeeListDto
        //        {
        //            EmployeeId = e.EmployeeId,
        //            FkUserId = e.FkUserId,

        //            EmployeeCode = e.EmployeeCode,
        //            FullName = e.FullName,

        //            PersonalEmail = e.PersonalEmail,
        //            PhoneNumber = e.PhoneNumber,

        //            EmploymentType = e.EmploymentType,
        //            JoiningDate = e.JoiningDate,

        //            IsActive = e.IsActive,

        //            DepartmentName = e.FkDepartment != null
        //                ? e.FkDepartment.DepartmentName
        //                : "N/A",

        //            DesignationName = e.FkDesignation != null
        //                ? e.FkDesignation.DesignationName
        //                : "N/A",

        //            Roles = e.FkUser.UserRoles
        //                .Select(ur => ur.FkRole.RoleName)
        //                .ToList()
        //        })
        //        .ToListAsync();

        //    return result;
        //}
        #endregion

        #region Commented GetAllUsersWithRolesAsync from users table

        //20_sept_2026 Code
        //async Task<List<UserListDto>> GetAllUsersWithRolesAsync()
        //{
        //    var result = await _context.Users

        //        .Include(u => u.UserRoles)
        //        .ThenInclude(ur => ur.FkRole)

        //        .Include(u => u.FkClient)

        //        .Select(u => new UserListDto
        //        {
        //            UserId = u.UserId,

        //            UserName = u.UserName,

        //            UserEmail = u.UserEmail,

        //            IsActive = u.IsActive ?? false,

        //            clientName = u.FkClient != null
        //                ? u.FkClient.ClientName
        //                : "N/A",


        //            Roles = u.UserRoles.Select(ur => new UserRoleDto
        //            {
        //                UserRoleId = ur.UserRoleId,

        //                RoleId = ur.FkRoleId,

        //                RoleName = ur.FkRole.RoleName

        //            }).ToList()

        //        })

        //        .ToListAsync();

        //    return result;
        //} //***********ENDED******

        //public async Task<IEnumerable<UserListDto>> GetAllUsersWithRolesAsync()
        //{
        //    var result = await _context.Users
        //  .Include(u => u.UserRoles).ThenInclude(ur => ur.FkRole)
        //  .Include(u => u.FkClient)
        //  .Select(u => new UserListDto
        //  {
        //      UserId = u.UserId,
        //      UserName = u.UserName,
        //      UserEmail = u.UserEmail,
        //      IsActive = u.IsActive ?? false,
        //      ClientType = u.FkClient != null ? u.FkClient.ClientType : "N/A",
        //      Roles = u.UserRoles.Select(ur => ur.FkRole.RoleName).ToList(),

        //  }).ToListAsync();
        //    return result;
        //}
        public async Task<List<UserListDto>> GetAllUsersWithRolesAsync()
        {
            return await _context.Users

                .Include(u => u.UserRoles)
                    .ThenInclude(ur => ur.FkRole)

                .Include(u => u.FkClient)

                //.Include(u => u.Employee)

                .Select(u => new UserListDto
                {
                    UserId = u.UserId,

                    UserName = u.UserName,

                    UserEmail = u.UserEmail,

                    IsActive = u.IsActive ?? false,

                    clientName = u.FkClient != null
                        ? u.FkClient.ClientName
                        : "N/A",

                    EmployeeCode = _context.Employees
                    .Where(e => e.FkUserId == u.UserId)
                    .Select(e => e.EmployeeCode)
                    .FirstOrDefault(),

                    Roles = u.UserRoles
                        .Select(ur => new UserRoleDto
                        {
                            UserRoleId = ur.UserRoleId,
                            RoleId = ur.FkRoleId,
                            RoleName = ur.FkRole.RoleName
                        })
                        .ToList()
                })
                .ToListAsync();
        }
        #endregion
    }
}
