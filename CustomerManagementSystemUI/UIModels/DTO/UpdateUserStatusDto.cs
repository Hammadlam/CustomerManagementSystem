using CustomerManagementSystemAPI.Models.DTO;

namespace CustomerManagementSystemUI.Models.DTO
{
    public class UpdateUserStatusDto
    {
        public int UserId { get; set; }

        public bool IsActive { get; set; }
    }

}
