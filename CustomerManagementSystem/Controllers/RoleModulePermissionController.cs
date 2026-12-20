using CustomerManagementSystemAPI.Data.IRepository;
using CustomerManagementSystemAPI.Models.DTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CustomerManagementSystemAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]

    [Authorize(Roles = "SuperAdmin")]
    public class RoleModulePermissionController : ControllerBase
    {
        private readonly IRoleModulePermissionRepository _repo;

        public RoleModulePermissionController(
            IRoleModulePermissionRepository repo)
        {
            _repo = repo;
        }

        [HttpGet("role/{roleId}")]
        public async Task<IActionResult> GetByRole(int roleId)
        {
            var result = await _repo.GetByRoleIdAsync(roleId);

            return Ok(result);
        }

        [HttpPost("save")]
        public async Task<IActionResult> Save(
            [FromBody] RolePermissionSaveDto dto)
        {
            var result = await _repo.SaveAsync(dto);

            return Ok(new
            {
                success = result
            });
        }

        [HttpPost("save-bulk")]
        public async Task<IActionResult> SaveBulk(
            [FromBody] RolePermissionBulkDto dto)
        {
            var result = await _repo.SaveBulkAsync(dto);

            return Ok(new
            {
                success = result
            });
        }
    }
}
