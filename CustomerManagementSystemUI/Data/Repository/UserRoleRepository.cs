using CustomerManagementSystemUI.Data.APIUtility;
using CustomerManagementSystemUI.Data.IRepository;
using CustomerManagementSystemUI.Models.DTO;
using CustomerManagementSystemUI.UIModels.DTO;
using Newtonsoft.Json;
using System.Net.Http.Json;

namespace CustomerManagementSystemUI.Data.Repository
{
    public class UserRoleRepository : IUserRoleRepository
    {
        private readonly ApiService _api;

        public UserRoleRepository(ApiService api)
        {
            _api = api;
        }

        #region GET USERS WITH ROLES
        public async Task<List<UserListDto>> GetAllUsersWithRolesAsync()
        {
            var client = _api.CreateClient();

            var response =
                await client.GetAsync($"{ApiUtility.BaseUrl}userrole/users-with-roles");

            var content = await response.Content.ReadAsStringAsync();

            response.EnsureSuccessStatusCode();
            var users =
           JsonConvert.DeserializeObject<List<UserListDto>>(content);

            return users ?? new List<UserListDto>();
        }
       
        #endregion

        #region ASSIGN ROLE
        public async Task<bool> AssignRoleAsync(AssignRoleDto dto)
        {
            var client = _api.CreateClient();

            var response =
                await client.PostAsJsonAsync(
                    $"{ApiUtility.BaseUrl}userrole/assign",dto);

            if (!response.IsSuccessStatusCode)
                return false;

            return await response.Content
                .ReadFromJsonAsync<bool>();
        }


        //public async Task<bool> AssignRoleAsync(AssignRoleDto dto)
        //{
        //    var client = _api.CreateClient();

        //    var response = await client.PostAsJsonAsync
        //    (
        //        "api/userrole/assign",
        //        dto
        //    );

        //    return response.IsSuccessStatusCode;
        //}
        #endregion

        #region GET USER CLIENT ID
        public async Task<UserClientDto?> GetUserClientAsync(int userId)
        {
            var client = _api.CreateClient();

            var response = await client.GetAsync( $"{ApiUtility.BaseUrl}userrole/user-client/{userId}");

            if (!response.IsSuccessStatusCode)
                return null;

            return await response.Content
                .ReadFromJsonAsync<UserClientDto>();
        }
        #endregion

        public async Task<List<UserRoleDto>> GetAllAsync()
        {
            var client = _api.CreateClient();

            var response =
                await client.GetAsync($"{ApiUtility.BaseUrl}userrole/all");

            response.EnsureSuccessStatusCode();

            return await response.Content
                .ReadFromJsonAsync<List<UserRoleDto>>()
                ?? new List<UserRoleDto>();
        }

        public async Task<List<UserRoleDto>> GetByUserIdAsync(int userId)
        {
            var client = _api.CreateClient();

            var response =
                await client.GetAsync($"{ApiUtility.BaseUrl}userrole/user/{userId}");

            response.EnsureSuccessStatusCode();

            return await response.Content
                .ReadFromJsonAsync<List<UserRoleDto>>()
        ?? new List<UserRoleDto>();
        }

        public async Task<List<RoleDto>> GetRolesAsync()
        {
            var client = _api.CreateClient();

            var response =
                await client.GetAsync($"{ApiUtility.BaseUrl}userrole/roles");

            response.EnsureSuccessStatusCode();

            return await response.Content
                .ReadFromJsonAsync<List<RoleDto>>()
                ?? new List<RoleDto>();
        }

        #region REMOVE ROLE
        //public async Task<bool> RemoveRoleAsync(int id)
        //{
        //    var client = _api.CreateClient();

        //    var response = await client.DeleteAsync
        //    (
        //        $"api/userrole/remove/{id}"
        //    );

        //    return response.IsSuccessStatusCode;
        //}
        public async Task<bool> RemoveRoleAsync(int userRoleId)
        {
            var client = _api.CreateClient();

            var response =
                await client.DeleteAsync(
                     $"{ApiUtility.BaseUrl}userrole/remove/{userRoleId}");

            if (!response.IsSuccessStatusCode)
                return false;

            return await response.Content
                .ReadFromJsonAsync<bool>();
        }
        #endregion
    }
}