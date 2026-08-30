using CustomerManagementSystemUI.Data.APIUtility;
using CustomerManagementSystemUI.Data.IRepository;
using CustomerManagementSystemUI.Models;
using CustomerManagementSystemUI.Models.DTO;
using Microsoft.EntityFrameworkCore;

namespace CustomerManagementSystemUI.Data.Repository
{
    public class ClientRepository : IClientRepository
    {
        private readonly ApiService _api;

        public ClientRepository(ApiService api)
        {
            _api = api;
        }

        #region GET ALL

        public async Task<List<ClientDto>>  GetAllAsync()
        {
            var client = _api.CreateClient();

            var response =
                await client.GetAsync(
                    $"{ApiUtility.BaseUrl}client/all");

            response.EnsureSuccessStatusCode();

            return await response.Content
                .ReadFromJsonAsync<List<ClientDto>>()
                ?? new List<ClientDto>();
        }

        #endregion


        #region GET BY ID

        public async Task<ClientDto?>
            GetByIdAsync(int id)
        {
            var client = _api.CreateClient();

            var response =
                await client.GetAsync(
                    $"{ApiUtility.BaseUrl}client/{id}");

            response.EnsureSuccessStatusCode();

            return await response.Content
                .ReadFromJsonAsync<ClientDto>();
        }

        #endregion


        #region Insert + Update

        public async Task<bool> SaveAsync(ClientDto dto)
        {
            var client = _api.CreateClient();

            var response =
                await client.PostAsJsonAsync(
                    $"{ApiUtility.BaseUrl}client/save",
                    dto);

            if (!response.IsSuccessStatusCode)
                return false;

            return await response.Content
                .ReadFromJsonAsync<bool>();
        }

        #endregion


        #region DELETE

        public async Task<bool> DeleteAsync(int id)
        {
            var client = _api.CreateClient();

            var response =
                await client.DeleteAsync(
                    $"{ApiUtility.BaseUrl}client/delete/{id}");

            if (!response.IsSuccessStatusCode)
                return false;

            return await response.Content
                .ReadFromJsonAsync<bool>();
        }

        #endregion
    } 

}

