using CustomerManagementSystemUI.Data.IRepository;
using CustomerManagementSystemUI.Models.DTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CustomerManagementSystemUI.Controllers.SuperAdmin
{
    //[Authorize(Roles = "SuperAdmin")]
    public class SuperAdminController : Controller
    {
        private readonly IUserRoleRepository _repo;  
        private readonly IRoleRepository _roleRepo;

        public SuperAdminController(IUserRoleRepository repo,IRoleRepository roleRepo)
        {
            _repo = repo;
            _roleRepo = roleRepo;
        }
        [Authorize]
        [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
        public IActionResult SuperAdmin()
        {
            var userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
                return RedirectToAction("SignIn", "Users");

            return View();
        }

        //[Authorize(Roles = "SuperAdmin")]
        [HttpGet]
        public async Task<IActionResult> GetAllData()
        {
            var users = await _repo.GetAllUsersWithRolesAsync();

            var roles = await _roleRepo.GetAllAsync();

            return Json(new
            {
                users= users,
               roles=  roles
            });
        }

        [HttpPost]
        public async Task<IActionResult> AssignRole([FromBody] AssignRoleDto dto)
        {
            var result = await _repo.AssignRoleAsync(dto);

            return Json(new { success = result });
        }

        [HttpGet]
        public async Task<IActionResult> GetMyClient()
        {
            var userId = HttpContext.Session.GetInt32("UserId");

            if (!userId.HasValue)
            {
                return Json(new
                {
                    success = false,
                    message = "User session expired."
                });
            }

            var result = await _repo.GetUserClientAsync(userId.Value);

            if (result == null)
            {
                return Json(new
                {
                    success = false,
                    message = "Unalbe to check client."
                });
            }

            return Json(new
            {
                success = true,
                hasClient = result.HasClient,
                clientId = result.ClientId
            });
        }

        [HttpDelete]
        public async Task<IActionResult> RemoveRole(int id)
        {
            var result = await _repo.RemoveRoleAsync(id);

            return Json(new { success = result });
        }
    }
}