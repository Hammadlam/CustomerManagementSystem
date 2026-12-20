namespace CustomerManagementSystemUI.Models.DTO
{
    public class UserListDto
    {
        public int UserId { get; set; }
        public string UserName { get; set; }
        public string UserEmail { get; set; }
        public bool IsActive { get; set; }
        public string ClientName { get; set; }  // "School" | "Company"
        public string? EmployeeCode { get; set; }
        public List<UserRoleDto> Roles { get; set; } = new();

    }

}
