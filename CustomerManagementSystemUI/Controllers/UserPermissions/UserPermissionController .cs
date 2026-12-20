using CustomerManagementSystemUI.Data.APIUtility;
using CustomerManagementSystemUI.Data.IRepository;
using CustomerManagementSystemUI.Models.DTO;
using Microsoft.AspNetCore.Mvc;

namespace CustomerManagementSystemUI.Controllers.UserPermissions
{
    public class UserPermissionController : Controller
    { 
        private readonly IUserPermissionRepository _repo;

        public UserPermissionController(
            IUserPermissionRepository repo)
        {
            _repo = repo;
        }

        [HttpGet]
        public async Task<IActionResult> GetMenu()
        {
            var userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
                return Unauthorized();


            var result = await _repo.GetMenuAsync(userId.Value);

            return Content( result,"application/json");
            //var result =
            //    await _repo.GetMenuAsync(userId);

            //return Content(
            //    result,
            //    "application/json");
        }
        [HttpGet]
        public async Task<IActionResult> GetModuleTree()
        {
            var result = await _repo.GetModuleTreeAsync();

            return Content(result, "application/json");
        }
        [HttpGet]
        public async Task<IActionResult> GetByUser(int userId)
        {
            if (userId <= 0)
                return BadRequest();

            var result =
                await _repo.GetByUserAsync(userId);

            return Content(
                result,
                "application/json");
        }

        [HttpPost]
        public async Task<IActionResult> Assign( [FromBody] UserModulePermissionDto dto)
        {
            var result =
                await _repo.AssignPermissionAsync(dto);

            return Content(
                result,
                "application/json");
        }

        [HttpDelete]
        public async Task<IActionResult> Remove(int id)
        {
            var result =
                await _repo.RemovePermissionAsync(id);

            return Content(
                result,
                "application/json");
        }
    }
}
