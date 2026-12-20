using CustomerManagementSystemAPI.Models;
using CustomerManagementSystemUI.Data.APIUtility;
using CustomerManagementSystemUI.Data.IRepository;
using CustomerManagementSystemUI.Models.DTO;
using System.Net.Http.Json;

namespace CustomerManagementSystemUI.Data.Repository
{
    public class RoleModulePermissionRepository
    : IRoleModulePermissionRepository
    {
        private readonly ApiService _api;

        public RoleModulePermissionRepository(ApiService api)
        {
            _api = api;
        }

        public async Task<string> GetByRoleAsync(int roleId)
        {
            var client = _api.CreateClient();

            var response =
                await client.GetAsync(
                    $"{ApiUtility.BaseUrl}RoleModulePermission/role/{roleId}");

            return await response.Content
                .ReadAsStringAsync();
        }


        public async Task<string> SaveAsync(
        RolePermissionSaveDto dto)
        {
            var client = _api.CreateClient();

            var response = await client.PostAsJsonAsync($"{ApiUtility.BaseUrl}RoleModulePermission/save", dto); 

            response.EnsureSuccessStatusCode();

            return await response.Content.ReadAsStringAsync();
        }


        public async Task<string> SaveBulkAsync(
        RolePermissionBulkDto dto)
        {
            var client = _api.CreateClient();

            var response =
                await client.PostAsJsonAsync(
                    $"{ApiUtility.BaseUrl}RoleModulePermission/save-bulk",
            dto);

            return await response.Content
                .ReadAsStringAsync();
        }
        public async Task<string> GetModuleTreeAsync()
        {
            var client = _api.CreateClient();
            var response = await client.GetAsync($"{ApiUtility.BaseUrl}UserPermission/module-tree");

            return await response.Content.ReadAsStringAsync();
            //return await _apiService.GetAsync(
            //    $"{ApiUtility.BaseUrl}UserPermission/module-tree");
        }

    }
}