using CustomerManagementSystemAPI.Data.IRepository;
using CustomerManagementSystemAPI.Models;
using CustomerManagementSystemAPI.Models.DTO;
using Microsoft.EntityFrameworkCore;

namespace CustomerManagementSystemAPI.Data.Repository
{
    public class AttendanceRepository : IAttendanceRepository
    {
        private readonly ManagementSystemDbContext _context;
        public AttendanceRepository(ManagementSystemDbContext context)
        {
            _context = context;
        }

        #region Mark Attendance
        public async Task<bool> MarkAttendanceAsync(AttendanceMarkDto dto)
        {
            //bool exists = await _context.Attendances

            //    .AnyAsync(x =>
            //        x.FkEmployeeCode == dto.FkEmployeeCode &&
            //        x.AttendanceDate.Value.Date == dto.AttendanceDate.Date);
            var attendanceDate = dto.AttendanceDate.Date;
            var nextDate = attendanceDate.AddDays(1);

            bool exists = await _context.Attendances.AnyAsync(x =>
                x.FkEmployeeCode == dto.FkEmployeeCode &&
                x.AttendanceDate.HasValue &&
                x.AttendanceDate.Value >= attendanceDate &&
                x.AttendanceDate.Value < nextDate
            );
            if (exists)
                return false;

            await _context.Attendances.AddAsync
            (
                new Attendance
                {
                    FkEmployeeCode = dto.FkEmployeeCode,

                    AttendanceDate = dto.AttendanceDate,

                    Present = dto.Present,

                    Absent = dto.Absent,

                    TimeIn = dto.TimeIn,

                    BreakIn = dto.BreakIn,

                    BreakOut = dto.BreakOut,

                    TimeOut = dto.TimeOut,

                    IsManual = dto.IsManual,

                    UpdatedBy = dto.UpdatedBy
                }
            );

            return await _context.SaveChangesAsync() > 0;
        }
        #endregion

        #region Get Attendance Employees

        public async Task<List<AttendanceListDto>>  GetAttendanceEmployeesAsync(){
            return await _context.Employees
                .Where(x => x.IsActive && !x.IsDeleted)
                .Select(x => new AttendanceListDto
                {
                    EmployeeCode = x.EmployeeCode,
                    EmployeeName = x.FullName
                })
                .OrderBy(x => x.EmployeeName)
                .ToListAsync();
        }

        #endregion

        #region  Attendance List
        public async Task<List<AttendanceListDto>> GetAttendanceListAsync()
        {
            return await _context.Attendances

                .Include(x => x.FkEmployeeCodeNavigation)

                .Select(x => new AttendanceListDto
                {
                    AttendanceId = x.AttendanceId,

                    EmployeeCode = x.FkEmployeeCode,

                    EmployeeName =
                        x.FkEmployeeCodeNavigation.FullName,

                    AttendanceDate = x.AttendanceDate,

                    Present = x.Present,

                    Absent = x.Absent,

                    TimeIn = x.TimeIn,

                    TimeOut = x.TimeOut,

                    IsManual = x.IsManual
                })

                .OrderByDescending(x => x.AttendanceDate)

                .ToListAsync();
        }
        #endregion

        #region Monthly Attendance
        public async Task<List<MonthlyAttendanceDto>>GetMonthlyAttendanceAsync(int month,int year)
        {
            return await _context.Attendances

                .Include(x => x.FkEmployeeCodeNavigation)

                .Where(x =>
                     x.AttendanceDate.HasValue && x.AttendanceDate.Value.Month == month && x.AttendanceDate.Value.Year == year)

                .GroupBy(x => new
                {
                    x.FkEmployeeCode,
                    x.FkEmployeeCodeNavigation.FullName
                })

                .Select(g => new MonthlyAttendanceDto
                {
                    EmployeeCode =
                        g.Key.FkEmployeeCode,

                    EmployeeName =
                        g.Key.FullName,

                    TotalPresent =
                        g.Count(x => x.Present),

                    TotalAbsent =
                        g.Count(x => x.Absent),

                    WorkingDays =
                        g.Count()
                })

                .ToListAsync();
        }
        #endregion

        #region Attendance Report
        public async Task<AttendanceReportDto>GetAttendanceReportAsync(int month,int year)
        {
            var attendance = await _context.Attendances

                .Where(x =>
                   x.AttendanceDate.HasValue &&
            x.AttendanceDate.Value.Month == month &&
            x.AttendanceDate.Value.Year == year)


                .ToListAsync();

            int totalPresent =
                attendance.Count(x => x.Present);

            int totalAbsent =
                attendance.Count(x => x.Absent);

            int total =
                totalPresent + totalAbsent;

            return new AttendanceReportDto
            {
                TotalEmployees =
                    attendance
                    .Select(x => x.FkEmployeeCode)
                    .Distinct()
                    .Count(),

                TotalPresent = totalPresent,

                TotalAbsent = totalAbsent,

                AttendancePercentage =
                    total == 0
                    ? 0
                    : ((decimal)totalPresent / total) * 100
            };
        }
        #endregion

        #region Get Attendance By ID

        public async Task<AttendanceDto?> GetAttendanceByIdAsync(int id)
        {
            var result =await _context.Attendances
                .Where(x => x.AttendanceId == id)
                .Select(x => new AttendanceDto
                {
                    AttendanceId = x.AttendanceId,
                    FkEmployeeCode = x.FkEmployeeCode,
                    AttendanceDate = x.AttendanceDate,
                    Present = x.Present,
                    Absent = x.Absent,
                    TimeIn = x.TimeIn,
                    BreakIn = x.BreakIn,
                    BreakOut = x.BreakOut,
                    TimeOut = x.TimeOut,
                    IsManual = x.IsManual
                })
                .FirstOrDefaultAsync();

            return result;
        }

        #endregion

        #region Add Attendance

        public async Task<(bool Success, string? Error)> AddAttendanceAsync(
            Attendance attendance)
        {
            bool exists = await _context.Attendances.AnyAsync(x =>
                x.FkEmployeeCode == attendance.FkEmployeeCode &&
                x.AttendanceDate.HasValue &&
                x.AttendanceDate.Value.Date ==
                attendance.AttendanceDate.Value.Date
            );

            if (exists)
                return (false, "Attendance already exists for this employee on this date.");

            await _context.Attendances.AddAsync(attendance);

            bool saved = await _context.SaveChangesAsync() > 0;

            return saved
                ? (true, null)
                : (false, "Unable to save attendance.");
        }

        #endregion

        #region Update Attendance

        public async Task<bool> UpdateAttendanceAsync(AttendanceDto dto)
        {
            var attendance = await _context.Attendances
                .FirstOrDefaultAsync(x => x.AttendanceId == dto.AttendanceId);

            if (attendance == null)
                return false;

            var attendanceDate = (dto.AttendanceDate ?? DateTime.UtcNow).Date;

            bool duplicateExists = await _context.Attendances.AnyAsync(x =>
                x.AttendanceId != dto.AttendanceId &&
                x.FkEmployeeCode == dto.FkEmployeeCode &&
                x.AttendanceDate.HasValue &&
                x.AttendanceDate.Value.Date == attendanceDate
            );

            if (duplicateExists)
                throw new InvalidOperationException(
                    "Attendance already exists for this employee on this date."
                );

            attendance.FkEmployeeCode = dto.FkEmployeeCode;
            attendance.AttendanceDate = attendanceDate;
            attendance.Present = dto.Present;
            attendance.Absent = dto.Absent;
            attendance.TimeIn = dto.TimeIn;
            attendance.BreakIn = dto.BreakIn;
            attendance.BreakOut = dto.BreakOut;
            attendance.TimeOut = dto.TimeOut;
            attendance.IsManual = dto.IsManual;
            attendance.UpdatedBy = dto.UpdatedBy;
            //return await _context.SaveChangesAsync() > 0;
            await _context.SaveChangesAsync();
            return true;
        }

        #endregion

        #region Delete Attendance

        public async Task<bool> DeleteAttendanceAsync(int id)
        {
            var attendance = await _context.Attendances
                .FirstOrDefaultAsync(x => x.AttendanceId == id);

            if (attendance == null)
                return false;

            _context.Attendances.Remove(attendance);

            return await _context.SaveChangesAsync() > 0;
        }

        #endregion
    }
}
