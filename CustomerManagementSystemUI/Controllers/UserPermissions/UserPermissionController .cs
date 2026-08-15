using CustomerManagementSystemUI.Data.IRepository;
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

        public IActionResult Index()
        {
            return View();
        }
    }
}
