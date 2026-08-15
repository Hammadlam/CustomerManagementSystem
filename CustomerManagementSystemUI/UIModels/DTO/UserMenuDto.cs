using CustomerManagementSystemAPI.Models.DTO;

namespace CustomerManagementSystemUI.Models.DTO
{
    public class UserMenuDto
    {
        public int ModuleId { get; set; }

        public string ModuleName { get; set; } = string.Empty;

        public string? IconClass { get; set; }

        public int DisplayOrder { get; set; }

        public List<SubMenuDto> SubModules { get; set; } = new();
    }

}
