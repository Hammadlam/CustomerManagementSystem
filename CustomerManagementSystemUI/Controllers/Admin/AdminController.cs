using CustomerManagementSystemUI.Data.IRepository;
using CustomerManagementSystemUI.Models.DTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

//namespace CustomerManagementSystemUI.Controllers.Super_Admin___Admin
namespace CustomerManagementSystemUI.Controllers.Admin

{
    //[Authorize(Roles = "Admin,SuperAdmin")]
    public class AdminController : Controller
    {
        private readonly IUserRoleRepository _repo;
        public AdminController(IUserRoleRepository repo)
        {
            _repo = repo;
        }

        [Authorize]
        [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
        public IActionResult Admin()
        {
            return View();
        }
        public async Task<IActionResult> GetDashboardData()
        {

            var userId = HttpContext.Session.GetInt32("UserId");

            if (!userId.HasValue)
            {
                return Unauthorized();
            }

            var data = await _repo.GetAdminDashboardDataAsync(userId.Value);

            return Json(data);
            //var data = await _repo.GetAllUsersWithRolesAsync();
            //return Json(data);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateUser([FromBody] AdminUpdateUserDto dto)
        {
            var adminUserId =
                HttpContext.Session.GetInt32("UserId");

            if (!adminUserId.HasValue)
                return Unauthorized();

            var result = await _repo.UpdateAdminUserAsync( adminUserId.Value, dto);

            return Json(new
            {
                success = result
            });
        }
    }
}
