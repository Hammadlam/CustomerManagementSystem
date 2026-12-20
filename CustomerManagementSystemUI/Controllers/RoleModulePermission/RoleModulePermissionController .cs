using CustomerManagementSystemUI.Data.IRepository;
using CustomerManagementSystemUI.Models.DTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CustomerManagementSystemUI.Controllers.RoleModulePermission
{
    [Authorize(Roles = "SuperAdmin")]
    public class RoleModulePermissionController : Controller
    {
        private readonly IRoleModulePermissionRepository _repo;

        public RoleModulePermissionController(
            IRoleModulePermissionRepository repo)
        {
            _repo = repo;
        }

        public IActionResult RolePermission()
        {
           
            return View();
        }
        //public IActionResult Index()
        //{

        //    return View();
        //}

        [HttpGet]
        public async Task<IActionResult> GetByRole(int roleId)
        {
            var result = await _repo.GetByRoleAsync(roleId);
 
            return Content(result, "application/json");
        }

        [HttpGet]
        public async Task<IActionResult> GetModuleTree()
        {
            var result =
                await _repo.GetModuleTreeAsync();

            return Content(
                result,
                "application/json");
        }

        [HttpPost]
        public async Task<IActionResult> SaveBulk( 
        [FromBody] RolePermissionBulkDto dto)
        {
            if (dto == null || dto.RoleId <= 0)
                return BadRequest();

            var result =
                await _repo.SaveBulkAsync(dto);

            return Content(
                result,
                "application/json");
        }
    }
}
