namespace CustomerManagementSystemAPI.Models.DTO
{
    public class SubModulePermissionDto
    {
        public int SubModuleId { get; set; }

        public string SubModuleName { get; set; } = string.Empty;

        public string RouteUrl { get; set; } = string.Empty;

        public string? IconClass { get; set; }
    }

}
