using CustomerManagementSystemAPI.Data.IRepository;
using CustomerManagementSystemAPI.Models.DTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CustomerManagementSystemAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    //[Authorize(Roles = "Admin,SuperAdmin")]          // JWT role check
    public class AdminController : ControllerBase
    {
        private readonly IUserRoleRepository _repo;
        public AdminController(IUserRoleRepository repo) => _repo = repo;

        [HttpGet("dashboard/{userId}")]
        public async Task<IActionResult> Dashboard(int userId)
        {
            var result =
                await _repo.GetAdminDashboardDataAsync(userId);

            return Ok(result);
        }

        [HttpPut("update-user/{adminUserId}")]
        public async Task<IActionResult> UpdateUser(int adminUserId, [FromBody] AdminUpdateUserDto dto)
        {
            if (dto == null)
                return BadRequest("Invalid user data.");

            var result = await _repo.UpdateAdminUserAsync( adminUserId,dto);

            if (!result)
                return BadRequest(
                    "User could not be updated.");

            return Ok(true);
        }
        //[HttpGet("dashboard")]
        //public async Task<IActionResult> Dashboard() =>
        //    Ok(await _repo.GetAllUsersWithRolesAsync());
    }
}
