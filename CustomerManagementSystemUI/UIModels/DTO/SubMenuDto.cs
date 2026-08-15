using CustomerManagementSystemAPI.Models.DTO;

namespace CustomerManagementSystemUI.Models.DTO
{
    public class SubMenuDto
    {
        public int SubModuleId { get; set; }

        public string SubModuleName { get; set; } = string.Empty;

        public string RouteUrl { get; set; } = string.Empty;

        public string? IconClass { get; set; }

        public int? DisplayOrder { get; set; }
    }

}
