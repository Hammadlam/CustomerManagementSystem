namespace CustomerManagementSystemAPI.Models.DTO
{
    public class AdminUpdateUserDto
    {
        public int UserId { get; set; }

        public string UserName { get; set; } = string.Empty;

        public string UserEmail { get; set; } = string.Empty;

        public int? RoleId { get; set; }

        public bool IsActive { get; set; }
    }

}
