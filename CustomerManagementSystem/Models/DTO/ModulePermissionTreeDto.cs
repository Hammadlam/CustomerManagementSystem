namespace CustomerManagementSystemAPI.Models.DTO
{
    public class ModulePermissionTreeDto
    {
        public int ModuleId { get; set; }

        public string ModuleName { get; set; } = string.Empty;

        public string? ModuleIcon { get; set; }

        public List<SubModulePermissionDto> SubModules { get; set; }
            = new();
    }

}
