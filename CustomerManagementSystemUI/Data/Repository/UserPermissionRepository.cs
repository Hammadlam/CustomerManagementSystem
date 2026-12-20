using CustomerManagementSystemAPI.Models;
using CustomerManagementSystemUI.Data.APIUtility;
using CustomerManagementSystemUI.Data.IRepository;
using CustomerManagementSystemUI.Models.DTO;
using System.Net.Http.Json;

namespace CustomerManagementSystemUI.Data.Repository
{
    public class UserPermissionRepository
    : IUserPermissionRepository
    {
        private readonly ApiService _api;

        public UserPermissionRepository(ApiService api)
        {
            _api = api;
        }

        public async Task<string> GetByUserAsync(int userId)
        {
            var client = _api.CreateClient();

            var response = await client.GetAsync($"{ApiUtility.BaseUrl}UserPermission/user/{userId}");
            
            return await response.Content
                .ReadAsStringAsync();
        }

        public async Task<string> GetAllPermissionsAsync()
        {
            var client = _api.CreateClient();

            var response =
                await client.GetAsync(
                    $"{ApiUtility.BaseUrl}UserPermission/all");

            return await response.Content
                .ReadAsStringAsync();
        }
        public async Task<string> GetModuleTreeAsync()
        {
            var client = _api.CreateClient();

            var response =
                await client.GetAsync(
                    $"{ApiUtility.BaseUrl}UserPermission/module-tree");

            return await response.Content
                .ReadAsStringAsync();
        }

        public async Task<string> GetMenuAsync(int userId)
        {
            var client = _api.CreateClient();

            var response = await client.GetAsync($"{ApiUtility.BaseUrl}UserPermission/menu/{userId}");

            response.EnsureSuccessStatusCode();

            return await response.Content.ReadAsStringAsync();
        }


        public async Task<string> AssignPermissionAsync(
            object dto)
        {
            var client = _api.CreateClient();

            var response =
                await client.PostAsJsonAsync(
                    $"{ApiUtility.BaseUrl}UserPermission/assign",
                    dto);

            return await response.Content
                .ReadAsStringAsync();
        }


        public async Task<string> RemovePermissionAsync(int id)
        {
            var client = _api.CreateClient();

            var response =
                await client.DeleteAsync(
                  $"{ApiUtility.BaseUrl}UserPermission/remove/{id}");

            return await response.Content
                .ReadAsStringAsync();
        }
    }
}