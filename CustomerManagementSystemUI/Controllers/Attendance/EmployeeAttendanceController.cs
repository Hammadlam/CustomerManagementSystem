using CustomerManagementSystemAPI.Models.DTO;
using CustomerManagementSystemUI.Data.APIUtility;
using CustomerManagementSystemUI.Models.DTO;
using CustomerManagementSystemUI.UIModels;
using CustomerManagementSystemUI.UIModels.DTO;
using Microsoft.AspNetCore.Http.Json;
using Microsoft.AspNetCore.Mvc;
using System.Text;
using System.Net.Http.Json;
using System.Text.Json;
using   AttendanceDto = CustomerManagementSystemUI.UIModels.DTO.AttendanceDto;

namespace CustomerManagementSystemUI.Controllers.Attendance
{
    public class EmployeeAttendanceController : Controller
    {
        private readonly HttpClient _httpClient;

        private readonly JsonSerializerOptions _jsonOptions =
      new JsonSerializerOptions
      {
          PropertyNameCaseInsensitive = true
      };

        public EmployeeAttendanceController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient();
            _httpClient.BaseAddress = new Uri(ApiUtility.BaseUrl);
        }

        public IActionResult EmployeeAttendance()
        {
            return View();
        }

        #region Commented old method GetAllAttendance
        //[HttpGet]
        //public async Task<IActionResult> GetAllAttendance()
        //{
        //    var response = await _httpClient.GetAsync($"{ApiUtility.BaseUrl}Attendance/GetAllAttendance");

        //    if (!response.IsSuccessStatusCode)
        //        return StatusCode((int)response.StatusCode);

        //    var json = await response.Content.ReadAsStringAsync();

        //    var data = JsonSerializer.Deserialize<List<AttendanceDto>>(
        //        json,
        //        new JsonSerializerOptions
        //        {
        //            PropertyNameCaseInsensitive = true
        //        });

        //    return Json(data);
        //}

        #endregion

        #region Get All Attendance

        [HttpGet]
        public async Task<IActionResult> GetAllAttendance()
        {
            var response = await _httpClient.GetAsync("Attendance/list");

            var json = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                return StatusCode((int)response.StatusCode, json);

            var data = JsonSerializer.Deserialize<List<AttendanceListDto>>(
                json, _jsonOptions);

            return Json(data ?? new List<AttendanceListDto>());
        }

        #endregion

        #region Commented GetUsers
        //[HttpGet]
        //public async Task<IActionResult> GetUsers()
        //{
        //    var response = await _httpClient.GetAsync($"{ApiUtility.BaseUrl}Attendance/users");

        //    if (!response.IsSuccessStatusCode)
        //        return BadRequest("Failed to load users");

        //    var json = await response.Content.ReadAsStringAsync();

        //    var users = JsonSerializer.Deserialize<List<UserDropdownDto>>(
        //        json,
        //        new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
        //    );

        //    return Json(users);
        //}
        #endregion

        #region Get Employees

        [HttpGet]
        public async Task<IActionResult> GetEmployees()
        {
            var response = await _httpClient.GetAsync("Attendance/employees");

            var json = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                return StatusCode((int)response.StatusCode, json);

            var data =
                JsonSerializer.Deserialize<List<AttendanceEmployeeDropdownDto>>(
                    json, _jsonOptions);

            return Json(data ?? new List<AttendanceEmployeeDropdownDto>());
        }

        #endregion

        #region Mark Attendance

        [HttpPost]
        public async Task<IActionResult> MarkAttendance(
            [FromBody] AttendanceMarkDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var response = await _httpClient.PostAsJsonAsync(
                "Attendance/mark", dto);

            dto.UpdatedBy = HttpContext.Session.GetInt32("UserId");
            
            var result = await response.Content.ReadAsStringAsync();

            return new ContentResult
            {
                StatusCode = (int)response.StatusCode,
                Content = result,
                ContentType = "application/json"
            };
        }

        #endregion

        #region Monthly Attendance

        [HttpGet]
        public async Task<IActionResult> GetMonthlyAttendance(
            int month, int year)
        {
            var response = await _httpClient.GetAsync(
                $"Attendance/monthly?month={month}&year={year}");

            var json = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                return StatusCode((int)response.StatusCode, json);

            var data = JsonSerializer.Deserialize<List<MonthlyAttendanceDto>>(
                json, _jsonOptions);

            return Json(data ?? new List<MonthlyAttendanceDto>());
        }

        #endregion

        #region Attendance Report

        [HttpGet]
        public async Task<IActionResult> GetAttendanceReport( int month, int year)
        {
            var response = await _httpClient.GetAsync( $"Attendance/report?month={month}&year={year}");

            var json = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                return StatusCode((int)response.StatusCode, json);

            var data = JsonSerializer.Deserialize<AttendanceReportDto>(
                json, _jsonOptions);

            return Json(data);
        }

        #endregion

        #region  GetAttendanceByID


        [HttpGet]
        public async Task<IActionResult> GetAttendanceByEmployeeId(int id)
        {
            using var client = new HttpClient();

            //var response = await client.GetAsync($"{ApiUtility.BaseUrl}Attendance/{id}");
             var response = await client.GetAsync($"{ApiUtility.BaseUrl}Attendance/GetByAttendanceId/{id}");

            var responseString = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                return Json(new { success = false, message = responseString });
            }

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            var attendance = JsonSerializer.Deserialize<AttendanceDto>(responseString, options);

            return Json(attendance);
        }

        #endregion

        #region Commented AddAttendance
        [HttpPost]
        public async Task<IActionResult> AddAttendance([FromBody] AttendanceDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var content = new StringContent(
                JsonSerializer.Serialize(dto),
                Encoding.UTF8,
                "application/json"
            );

            var response = await _httpClient.PostAsync($"{ApiUtility.BaseUrl}attendance/addattendance", content);

            if (!response.IsSuccessStatusCode)
                return BadRequest(await response.Content.ReadAsStringAsync());

            return Ok(new { message = "attendance added successfully" });
        }
        #endregion

        #region Commented UpdateAttendance
        [HttpPut]
        public async Task<IActionResult> UpdateAttendance([FromBody] AttendanceDto dto)
        {
            var userId = HttpContext.Session.GetInt32("UserId");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);


            if (userId == null)
                return Unauthorized(new { message = "Session expired. Please login again." });
            dto.UpdatedBy = userId.Value;

            //var response = await _httpClient.PutAsync($"{ApiUtility.BaseUrl}Attendance/UpdateAttendance", dto);
            var response = await _httpClient.PutAsJsonAsync($"{ApiUtility.BaseUrl}Attendance/UpdateAttendance", dto);
            if (!response.IsSuccessStatusCode)
                return NotFound("Attendance record not found");

            return Ok("Attendance updated successfully");
        }



        #endregion

        #region Commented  DeleteAttendance
        //[HttpDelete]
        //public async Task<IActionResult> DeleteAttendance(int id)
        //{
        //    var response = await _httpClient.DeleteAsync($"{ApiUtility.BaseUrl}Attendance/Delete?id={id}");

        //    if (!response.IsSuccessStatusCode)
        //        return NotFound("Attendance record not found");

        //    return Ok(new { message = "Attendance deleted successfully" });
        //}
        #endregion

    }
}
