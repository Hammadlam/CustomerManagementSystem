using CustomerManagementSystemAPI.Models;
using CustomerManagementSystemAPI.Models.DTO;

namespace CustomerManagementSystemAPI.Data.IRepository
{
    public interface IClientRepository
    {
        Task<List<ClientDto>> GetAllAsync();

        Task<ClientDto?> GetByIdAsync(int id);

        Task<bool> SaveAsync(ClientDto dto);
        //Task<bool> AddAsync(ClientSaveDto dto);

        //Task<bool> UpdateAsync(int id, ClientSaveDto dto);

        Task<bool> DeleteAsync(int id);
    }

}
