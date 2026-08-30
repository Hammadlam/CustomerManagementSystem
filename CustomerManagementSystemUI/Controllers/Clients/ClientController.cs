using CustomerManagementSystemUI.Data.IRepository;
using CustomerManagementSystemUI.Models.DTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CustomerManagementSystemUI.Controllers.SuperAdmin
{
    //[Authorize(Roles = "SuperAdmin")]
    public class ClientController : Controller
    {
        private readonly IClientRepository _repo;

        public ClientController(IClientRepository repo)
        {
            _repo = repo;
        }

        // PAGE
        public IActionResult Client()
        { 
            return View();
        }


        // GET ALL
        [HttpGet]
        public async Task<IActionResult>
            GetAll()
        {
            var result =
                await _repo.GetAllAsync();

            return Json(result);
        }


        // GET BY ID
        [HttpGet]
        public async Task<IActionResult>
            GetById(int id)
        {
            var result =
                await _repo.GetByIdAsync(id);

            return Json(result);
        }


        // INSERT / UPDATE
        [HttpPost]
        public async Task<IActionResult>Save([FromBody] ClientDto dto)
        {
            var result =
                await _repo.SaveAsync(dto);

            return Json(new
            {
                success = result
            });
        }


        // DELETE
        [HttpDelete]
        public async Task<IActionResult>
            Delete(int id)
        {
            var result =
                await _repo.DeleteAsync(id);

            return Json(new
            {
                success = result
            });
        }
    }
}