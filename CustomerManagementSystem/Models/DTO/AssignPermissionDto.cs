namespace CustomerManagementSystemAPI.Models.DTO
{
    public class AssignPermissionDto
    {
        //public int UserId { get; set; }
        public string FkEmployeeCode { get; set; } = string.Empty;

        public int ModuleId { get; set; }

        public int SubModuleId { get; set; }
        public bool IsAssigned { get; set; }
    
}

}
