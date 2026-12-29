using CustomerManagementSystemAPI.Models;
using CustomerManagementSystemAPI.Models.DTO;

namespace CustomerManagementSystemAPI.Data.IRepository
{
    public interface IAttendanceRepository
    {
        Task<List<AttendanceListDto>> GetAttendanceListAsync();
        Task<bool> MarkAttendanceAsync(AttendanceMarkDto dto);

        Task<AttendanceDto?> GetAttendanceByIdAsync(int id);
        Task<List<MonthlyAttendanceDto>> GetMonthlyAttendanceAsync(int month, int year);

        Task<AttendanceReportDto> GetAttendanceReportAsync(int month, int year);
        Task<List<AttendanceListDto>> GetAttendanceEmployeesAsync();
        Task<(bool Success, string? Error)> AddAttendanceAsync(Attendance attendance);
        Task<bool> UpdateAttendanceAsync(AttendanceDto dto);

        Task<bool> DeleteAttendanceAsync(int id);

    }
}
