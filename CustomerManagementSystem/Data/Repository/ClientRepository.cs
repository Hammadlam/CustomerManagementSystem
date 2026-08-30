using CustomerManagementSystemAPI.Data.IRepository;
using CustomerManagementSystemAPI.Models;
using CustomerManagementSystemAPI.Models.DTO;
using Microsoft.EntityFrameworkCore;

namespace CustomerManagementSystemAPI.Data.Repository
{
    public class ClientRepository : IClientRepository
    {
        private readonly ManagementSystemDbContext _context;
        public ClientRepository(ManagementSystemDbContext context)
        {
            _context = context;
        }
         // GET ALL CLIENTS
        public async Task<List<ClientDto>> GetAllAsync()
        {
            return await _context.Clients

                .Select(x => new ClientDto
                {
                    ClientId = x.ClientId,

                    ClientName = x.ClientName,

                    ClientType = x.ClientType
                })

                .ToListAsync();
        }

        // GET CLIENT BY ID
        public async Task<ClientDto?> GetByIdAsync(int id)
        {
            return await _context.Clients

                .Where(x => x.ClientId == id)

                .Select(x => new ClientDto
                {
                    ClientId = x.ClientId,

                    ClientName = x.ClientName,

                    ClientType = x.ClientType
                })

                .FirstOrDefaultAsync();
        }
        // INSERT + UPDATE
        public async Task<bool> SaveAsync(ClientDto dto)
        {
            // INSERT
            if (dto.ClientId == 0)
            {
                var client = new Client
                {
                    ClientName = dto.ClientName,

                    ClientType = dto.ClientType
                };

                await _context.Clients.AddAsync(client);

                return await _context.SaveChangesAsync() > 0;
            }


            // UPDATE
            var existingClient = await _context.Clients

                .FirstOrDefaultAsync(x =>
                    x.ClientId == dto.ClientId);


            // ID given hai lekin record exist nahi karta
            if (existingClient == null)
            {
                return false;
            }


            // Existing record update
            existingClient.ClientName = dto.ClientName;

            existingClient.ClientType = dto.ClientType;


            return await _context.SaveChangesAsync() > 0;
        }
        // DELETE CLIENT
        public async Task<bool> DeleteAsync(int id)
        {
            var client = await _context.Clients
                .FirstOrDefaultAsync(x => x.ClientId == id);

            if (client == null)
                return false;

            _context.Clients.Remove(client);

            return await _context.SaveChangesAsync() > 0;
        }
    }

}

