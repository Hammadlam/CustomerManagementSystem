namespace CustomerManagementSystemAPI.Models.DTO
{
    public class RolePermissionBulkDto
    {
        public int RoleId { get; set; }

        public List<RolePermissionSaveDto> Permissions { get; set; } = new();

    }
}


