namespace CustomerManagementSystemAPI.Models.DTO
{
    public class RolePermissionDto
    {
        public int PermissionId { get; set; }

        public int RoleId { get; set; }

        public int ModuleId { get; set; }

        public int SubModuleId { get; set; }

        public bool IsAssigned { get; set; }
    }
}

