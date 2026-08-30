using CustomerManagementSystemAPI.Data.IRepository;
using CustomerManagementSystemAPI.Models.DTO;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CustomerManagementSystemAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClientController : ControllerBase
    {
        private readonly IClientRepository _repo;
       public ClientController(IClientRepository repo)
        { 
            _repo = repo; 
        }

        // GET ALL
      
        [HttpGet("all")]
        public async Task<IActionResult> GetAll()
        {
            var result = await _repo.GetAllAsync();

            return Ok(result);
        }

        // GET BY ID
      
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _repo.GetByIdAsync(id);

            if (result == null)
                return NotFound("Client not found.");

            return Ok(result);
        }
          // Insert + Update (Save)
      
        [HttpPost("save")]
        public async Task<IActionResult> Save(
            [FromBody] ClientDto dto)
        {
            if (dto == null)
                return BadRequest("Invalid client data.");


            var result =
                await _repo.SaveAsync(dto);


            if (!result)
            {
                return BadRequest(
                    "Unable to save client."
                );
            }


            return Ok(new
            {
                success = true,

                message = dto.ClientId == 0
                    ? "Client added successfully."
                    : "Client updated successfully."
            });
        }

        // DELETE
      
        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _repo.DeleteAsync(id);

            if (!result)
                return NotFound("Client not found.");

            return Ok(new
            {
                success = true,
                message = "Client deleted successfully."
            });
        }
    }
}
