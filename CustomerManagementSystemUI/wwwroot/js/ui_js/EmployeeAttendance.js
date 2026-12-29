$(document).ready(function () {

    let attendanceModal;

    const modalElement = document.getElementById("editAttendanceModal");

    if (modalElement) {
        attendanceModal = new bootstrap.Modal(modalElement);
    }

    initializeFilters();
    setDefaultDate();

    loadEmployees();
    loadAllAttendance();
    loadMonthlyAttendance();
    loadAttendanceReport();


    // ==========================================
    // INITIALIZE FILTERS
    // ==========================================

    function initializeFilters() {

        const currentDate = new Date();

        $("#filterMonth").val(currentDate.getMonth() + 1);

        const currentYear = currentDate.getFullYear();

        for (let year = currentYear - 5; year <= currentYear + 1; year++) {
            $("#filterYear").append(
                `<option value="${year}">${year}</option>`
            );
        }

        $("#filterYear").val(currentYear);
    }


    // ==========================================
    // DEFAULT DATE
    // ==========================================

    function getTodayDate() {

        const date = new Date();

        return date.getFullYear() + "-" +
            String(date.getMonth() + 1).padStart(2, "0") + "-" +
            String(date.getDate()).padStart(2, "0");
    }

    function setDefaultDate() {
        $("#attendanceDate").val(getTodayDate());
    }


    // ==========================================
    // HTML ENCODING
    // ==========================================

    function escapeHtml(value) {

        return String(value ?? "").replace(/[&<>"']/g, function (char) {

            const entities = {
                "&": "&amp;",
                "<": "&lt;",
                ">": "&gt;",
                '"': "&quot;",
                "'": "&#39;"
            };

            return entities[char];
        });
    }


    // ==========================================
    // DATE / TIME HELPERS
    // ==========================================

    function getDateValue(value) {

        if (!value)
            return "";

        return String(value).split("T")[0];
    }

    function getTimeValue(value) {

        if (!value)
            return "";

        const parts = String(value).split("T");

        if (parts.length > 1)
            return parts[1].substring(0, 5);

        return String(value).substring(0, 5);
    }

    function combineDateAndTime(date, time) {

        if (!time)
            return null;

        return `${date}T${time}:00`;
    }

    function formatDate(value) {

        if (!value)
            return "-";

        return getDateValue(value);
    }

    function formatTime(value) {

        if (!value)
            return "-";

        return getTimeValue(value);
    }


    // ==========================================
    // LOAD EMPLOYEES
    // ==========================================

    function loadEmployees(selectedEmployeeCode = null) {

        $.ajax({

            url: "/EmployeeAttendance/GetEmployees",
            type: "GET",

            success: function (response) {

                const dropdowns = [
                    $("#employeeCode"),
                    $("#editEmployeeCode")
                ];

                dropdowns.forEach(function (dropdown) {

                    dropdown.empty();

                    dropdown.append(
                        `<option value="">Select Employee</option>`
                    );

                    response.forEach(function (employee) {

                        dropdown.append(`
                            <option value="${escapeHtml(employee.employeeCode)}">
                                ${escapeHtml(employee.employeeName)}
                                (${escapeHtml(employee.employeeCode)})
                            </option>
                        `);

                    });

                });

                if (selectedEmployeeCode) {
                    $("#editEmployeeCode").val(selectedEmployeeCode);
                }
            },

            error: function (xhr) {

                console.error("Employee loading error:", xhr.responseText);

                alert("Unable to load employees.");
            }
        });
    }


    // ==========================================
    // ADD ATTENDANCE
    // ==========================================

    $("#attendanceForm").on("submit", function (e) {

        e.preventDefault();

        const employeeCode = $("#employeeCode").val();
        const attendanceDate = $("#attendanceDate").val();
        const status = $("#attendanceStatus").val();

        if (!employeeCode || !attendanceDate) {
            alert("Please select employee and attendance date.");
            return;
        }

        const isPresent = status === "present";

        const dto = {

            fkEmployeeCode: employeeCode,

            attendanceDate: `${attendanceDate}T00:00:00`,

            present: isPresent,

            absent: !isPresent,

            timeIn: isPresent
                ? combineDateAndTime(attendanceDate, $("#timeIn").val())
                : null,

            breakIn: isPresent
                ? combineDateAndTime(attendanceDate, $("#breakIn").val())
                : null,

            breakOut: isPresent
                ? combineDateAndTime(attendanceDate, $("#breakOut").val())
                : null,

            timeOut: isPresent
                ? combineDateAndTime(attendanceDate, $("#timeOut").val())
                : null,

            isManual: $("#isManual").is(":checked")
        };

        const button = $("#saveAttendanceBtn");

        button.prop("disabled", true).text("Saving...");

        $.ajax({

            url: "/EmployeeAttendance/AddAttendance",

            type: "POST",

            contentType: "application/json",

            data: JSON.stringify(dto),

            success: function (response) {

                alert(response.message || "Attendance added successfully.");

                $("#attendanceForm")[0].reset();

                setDefaultDate();

                refreshAttendance();
            },

            error: function (xhr) {

                showError(xhr, "Unable to add attendance.");
            },

            complete: function () {

                button.prop("disabled", false)
                    .html('<i class="fa fa-save"></i> Mark Attendance');
            }
        });

    });


    // ==========================================
    // LOAD ALL ATTENDANCE
    // ==========================================

    function loadAllAttendance() {

        $.ajax({

            url: "/EmployeeAttendance/GetAllAttendance",

            type: "GET",

            success: function (response) {

                const tbody = $("#attendanceTableBody");

                tbody.empty();
                console.log(tbody)

                if (!response || response.length === 0) {

                    tbody.html(`
                        <tr>
                            <td colspan="9" class="text-center">
                                No attendance records found.
                            </td>
                        </tr>
                    `);

                    return;
                }

                response.forEach(function (item, index) {

                    const status = item.present
                        ? '<span class="badge bg-success">Present</span>'
                        : '<span class="badge bg-danger">Absent</span>';

                    tbody.append(`

                        <tr>

                            <td>${index + 1}</td>

                            <td>${escapeHtml(item.employeeCode)}</td>

                            <td>${escapeHtml(item.employeeName)}</td>

                            <td>${formatDate(item.attendanceDate)}</td>

                            <td>${status}</td>

                            <td>${formatTime(item.timeIn)}</td>

                            <td>${formatTime(item.timeOut)}</td>

                            <td>
                                ${item.isManual
                            ? '<span class="badge bg-warning text-dark">Yes</span>'
                            : '<span class="badge bg-secondary">No</span>'}
                            </td>

                            <td>

                                <button type="button"
                                        class="btn btn-sm btn-primary editAttendanceBtn"
                                        data-id="${item.attendanceId}">
                                    <i class="fa fa-edit"></i>
                                </button>

                                <button type="button"
                                        class="btn btn-sm btn-danger deleteAttendanceBtn"
                                        data-id="${item.attendanceId}">
                                    <i class="fa fa-trash"></i>
                                </button>

                            </td>

                        </tr>

                    `);

                });

            },

            error: function (xhr) {

                console.error("Attendance list error:", xhr.responseText);

                $("#attendanceTableBody").html(`
                    <tr>
                        <td colspan="9" class="text-center text-danger">
                            Failed to load attendance.
                        </td>
                    </tr>
                `);
            }
        });
    }


    // ==========================================
    // OPEN EDIT MODAL
    // ==========================================

    $(document).on("click", ".editAttendanceBtn", function () {

        const id = $(this).data("id");

        if (!id)
            return;

        $.ajax({

            url: "/EmployeeAttendance/GetAttendanceByEmployeeId",

            type: "GET",

            data: { id: id },

            success: function (item) {

                $("#editAttendanceId").val(item.attendanceId);

                $("#editAttendanceDate").val(
                    getDateValue(item.attendanceDate)
                );

                $("#editAttendanceStatus").val(
                    item.present ? "true" : "false"
                );

                $("#editTimeIn").val(getTimeValue(item.timeIn));

                $("#editBreakIn").val(getTimeValue(item.breakIn));

                $("#editBreakOut").val(getTimeValue(item.breakOut));

                $("#editTimeOut").val(getTimeValue(item.timeOut));

                $("#editIsManual").prop("checked", item.isManual);

                $("#editEmployeeCode").prop("disabled", true);

                loadEmployees(item.fkEmployeeCode);

                attendanceModal.show();
            },

            error: function (xhr) {

                showError(xhr, "Unable to load attendance record.");
            }
        });
    });


    // ==========================================
    // UPDATE ATTENDANCE
    // ==========================================

    $("#updateAttendanceBtn").on("click", function () {

        const id = Number($("#editAttendanceId").val());

        const employeeCode = $("#editEmployeeCode").val();

        const attendanceDate = $("#editAttendanceDate").val();

        const status = $("#editAttendanceStatus").val();

        console.log(id, employeeCode, attendanceDate, status);

        if (!id || !employeeCode || !attendanceDate) {
            alert("Please complete all required fields.");
            return;
        }

        const isPresent = status === "true";

        const dto = {

            attendanceId: id,

            fkEmployeeCode: employeeCode,

            attendanceDate: `${attendanceDate}T00:00:00`,

            present: isPresent,

            absent: !isPresent,

            timeIn: isPresent
                ? combineDateAndTime(attendanceDate, $("#editTimeIn").val())
                : null,

            breakIn: isPresent
                ? combineDateAndTime(attendanceDate, $("#editBreakIn").val())
                : null,

            breakOut: isPresent
                ? combineDateAndTime(attendanceDate, $("#editBreakOut").val())
                : null,

            timeOut: isPresent
                ? combineDateAndTime(attendanceDate, $("#editTimeOut").val())
                : null,

            isManual: $("#editIsManual").is(":checked")
        };

        const button = $("#updateAttendanceBtn");

        button.prop("disabled", true).text("Updating...");

        $.ajax({

            url: "/EmployeeAttendance/UpdateAttendance",

            type: "PUT",

            contentType: "application/json",

            data: JSON.stringify(dto),

            success: function (response) {

                alert(response.message || "Attendance updated successfully.");

                attendanceModal.hide();

                refreshAttendance();
            },

            error: function (xhr) {

                showError(xhr, "Unable to update attendance.");
            },

            complete: function () {

                button.prop("disabled", false).text("Update Attendance");
            }
        });

    });


    // ==========================================
    // DELETE ATTENDANCE
    // ==========================================

    $(document).on("click", ".deleteAttendanceBtn", function () {

        const id = $(this).data("id");

        if (!id)
            return;

        const confirmed = confirm(
            "Are you sure you want to delete this attendance record?"
        );

        if (!confirmed)
            return;

        const button = $(this);

        button.prop("disabled", true);

        $.ajax({

            url: "/EmployeeAttendance/DeleteAttendance",

            type: "DELETE",

            data: { id: id },

            success: function (response) {

                alert(response.message || "Attendance deleted successfully.");

                refreshAttendance();
            },

            error: function (xhr) {

                showError(xhr, "Unable to delete attendance.");
            },

            complete: function () {

                button.prop("disabled", false);
            }
        });

    });


    // ==========================================
    // MONTHLY ATTENDANCE
    // ==========================================

    $("#filterAttendanceBtn").on("click", function () {

        loadMonthlyAttendance();
        loadAttendanceReport();

    });


    function loadMonthlyAttendance() {

        const month = $("#filterMonth").val();
        const year = $("#filterYear").val();

        $.ajax({

            url: "/EmployeeAttendance/GetMonthlyAttendance",

            type: "GET",

            data: {
                month: month,
                year: year
            },

            success: function (response) {

                const tbody = $("#monthlyAttendanceBody");

                tbody.empty();

                if (!response || response.length === 0) {

                    tbody.html(`
                        <tr>
                            <td colspan="5" class="text-center">
                                No monthly attendance found.
                            </td>
                        </tr>
                    `);

                    return;
                }

                response.forEach(function (item) {

                    tbody.append(`

                        <tr>

                            <td>${escapeHtml(item.employeeCode)}</td>

                            <td>${escapeHtml(item.employeeName)}</td>

                            <td>${item.totalPresent}</td>

                            <td>${item.totalAbsent}</td>

                            <td>${item.workingDays}</td>

                        </tr>

                    `);

                });

            },

            error: function (xhr) {

                console.error("Monthly attendance error:", xhr.responseText);
            }
        });
    }


    // ==========================================
    // ATTENDANCE REPORT
    // ==========================================

    function loadAttendanceReport() {

        const month = $("#filterMonth").val();
        const year = $("#filterYear").val();

        $.ajax({

            url: "/EmployeeAttendance/GetAttendanceReport",

            type: "GET",

            data: {
                month: month,
                year: year
            },

            success: function (response) {

                $("#totalEmployees").text(response.totalEmployees ?? 0);

                $("#totalPresent").text(response.totalPresent ?? 0);

                $("#totalAbsent").text(response.totalAbsent ?? 0);

                $("#attendancePercentage").text(
                    Number(response.attendancePercentage ?? 0).toFixed(2) + "%"
                );
            },

            error: function (xhr) {

                console.error("Attendance report error:", xhr.responseText);
            }
        });
    }


    // ==========================================
    // REFRESH AFTER CRUD
    // ==========================================

    function refreshAttendance() {

        loadAllAttendance();
        loadMonthlyAttendance();
        loadAttendanceReport();
    }


    // ==========================================
    // ERROR HANDLER
    // ==========================================

    function showError(xhr, defaultMessage) {

        let message = defaultMessage;

        if (xhr.responseJSON) {

            message =
                xhr.responseJSON.message ||
                xhr.responseJSON.title ||
                message;

        }
        else if (xhr.responseText) {

            try {

                const result = JSON.parse(xhr.responseText);

                message =
                    result.message ||
                    result.title ||
                    message;

            }
            catch {
                message = xhr.responseText;
            }
        }

        alert(message);
    }

});

// $(document).ready(function () {
//     loadEmployeeDropdown();
//     loadDataTable();

//     // EDIT CLICK
//     $(document).on('click', '.edit-btn', function () {
//         editRow(this);
//     });

//     // SAVE CLICK
//     $(document).on('click', '.save-btn', function () {
//         saveRow(this);
//     });

// });
// function loadDataTable(id = null) {
//     $('#tblAttendance').DataTable({
//         destroy: true,
//         ajax: {
//             url: id
//                 ? '/EmployeeAttendance/GetAttendanceByEmployeeId?id=' + id
//                 : '/EmployeeAttendance/GetAllAttendance',
//             type: 'GET',
//             dataSrc: ''
//         },
       
//         columns: [

//             { data: 'fkUserId', className: 'no-edit' },

//             { data: 'userName', className: 'no-edit' },

//             {
//                 data: 'attendanceDate',
//                 className: 'no-edit',
//                 render: d => d ? moment(d).format('HH:mm') : '-'
//             },
//             {
//                 data: 'timeIn',
//                 className: 'editable-time',
//                 render: d => d ? moment(d).format('HH:mm') : '-'
//             },
            
//             {
//                 data: 'breakIn',
//                 className: 'editable-time',
//                 render: d => d ? moment(d).format('HH:mm') : '-'
//             },

//             {
//                 data: 'breakOut',
//                 className: 'editable-time',
//                 render: d => d ? moment(d).format('HH:mm') : '-'
//             },

//             {
//                 data: 'timeOut',
//                 className: 'editable-time',
//                 render: d => d ? moment(d).format('HH:mm') : '-'
//             },

//             //{
//             //    data: 'present',
//             //    className: 'editable-check',
//             //    render: d =>
//             //        `<input type="checkbox"
//             //    ${d ? 'checked' : ''}
//             //    style="accent-color:#0d6efd; pointer-events:none;">`
//             //},

          

//             {
//                 data: null,
//                 className: 'no-edit action-col',
//                 orderable: false,
//                 render: (data, type, row) => actionButtons(row.attendanceId)
//             }
//         ]
      
//     });
// }

// $(document).on("change", "#ddlEmployees", function () {

//     var selectedId = $(this).val();

//     if (selectedId) {
//         loadDataTable(selectedId);
//     } else {
//         loadDataTable(); // show all
//     }
// });

// $('#attendanceForm').on('submit', function (e) {

//     e.preventDefault(); 

//     const payload = {
//         fkUserId: parseInt($('#ddlEmployees').val()),

//         timeIn: $('#TimeIn').val(),
//         breakIn: $('#BreakIn').val(),
//         breakOut: $('#BreakOut').val(),
//         timeOut: $('#TimeOut').val(),

//         present: $('#Present').is(':checked'),
//         absent: $('#Absent').is(':checked'),

//         isManual: $('#IsManual').is(':checked')
//     };

//     console.log(payload); // debug

//     $.ajax({
//         url: '/EmployeeAttendance/AddAttendance',
//         type: 'POST',
//         contentType: 'application/json',
//         data: JSON.stringify(payload),

//         success: function (res) {

//             alert(res.message);

//             $('#attendanceForm')[0].reset();
            
//             loadDataTable();
//         },
//         error: function (err) {
//             console.log(err);
//             alert('Failed to save attendance');
//         }
//     });

// });

// function actionButtons(id) {
//     return `
//         <div class="btn-group">
//             <button class="btn btn-sm btn-primary edit-btn" style="background:none; color:#0d6efd; border:none; outline:none;">
//                 <i class="fa fa-pencil"></i>
//             </button>

//             <button class="btn btn-sm btn-success save-btn d-none" style="color: green; border:none outline:none;"
//                     data-id="${id}">
//                 <i class="fa fa-save"></i>
//             </button>

//             <button class="btn btn-sm btn-danger delete-btn" style="background:none; color:red; border:none; outline:none;"
//                     onclick="deleteAttendance(${id})">
//                 <i class="fa fa-trash"></i>
//             </button>
//         </div>`;
// }


// function editRow(btn) {

//     const table = $('#tblAttendance').DataTable();
//     const row = table.row($(btn).closest('tr')).node();

//     $(row).find('td').each(function (index) {

//         // Skip FKUserId, UserName & Actions
//         if (index === 0 || index === 1 || index === 2) return;

//         const cell = $(this);

//         // Checkbox column
//         if (cell.find('input[type="checkbox"]').length) {
//             cell.find('input').css('pointer-events', 'auto');
//         }
//         else {
//             const value = cell.text().trim();

//             cell.html(`
//                 <input type="time"
//                        class="form-control form-control-sm"
//                        value="${value !== '-' ? value : ''}" />
//             `);
//         }
//     });

//     // toggle buttons
//     $(btn).addClass('d-none');
//     $(btn).siblings('.save-btn').removeClass('d-none');
// }   
// //function editRow(btn) {
// //    const row = $(btn).closest('tr');

// //    row.find('td').each(function (index) {
// //        // Skip FKUserId, UserName & Action
// //        if (index === 0 || index === 1 || index === 8) return;

// //        const cell = $(this);

// //        // Checkboxes
// //        if (cell.find('input[type="checkbox"]').length) {
// //            cell.find('input').css('pointer-events', 'auto');
// //        }
// //        else {
// //            const value = cell.text().trim();
// //            cell.html(`<input type="time" class="form-control form-control-sm"  value="${value !== '-' ? value : ''}" />`);
// //        }
// //    });

// //    $(btn).addClass('d-none');                
// //    $(btn).siblings('.save-btn').removeClass('d-none'); 
// //}

// function saveRow(btn) {

//     const row = $(btn).closest('tr');
//     const table = $('#tblAttendance').DataTable();
//     const rowData = table.row(row).data();

//     const cells = row.find('td');

//     const payload = {
//         attendanceId: rowData.attendanceId,
//         fkUserId: rowData.fkUserId,

//         timeIn: formatTimeToDateTime($(cells[2]).find('input').val()),
//         timeOut: formatTimeToDateTime($(cells[3]).find('input').val()),
//         breakIn: formatTimeToDateTime($(cells[4]).find('input').val()),
//         breakOut: formatTimeToDateTime($(cells[5]).find('input').val()),

//         isManual: $(cells[6]).find('input').is(':checked')
//     };
    

//     $.ajax({
//         url: '/EmployeeAttendance/UpdateAttendance',
//         type: 'PUT',
//         contentType: 'application/json',
//         data: JSON.stringify(payload),

//         success: function () {
//             table.ajax.reload(null, false);
//             alert('Attendance Updated ✅');
//         },
//         error: function () {
//             alert('Update Failed ❌');
//         }
//     });
// }

// function deleteAttendance(id) {
//     if (!confirm("Are you sure you want to delete this record?"))
//         return;

//     $.ajax({
//         url: '/EmployeeAttendance/DeleteAttendance?id=' + id,
//         type: 'DELETE',
//         success: function () {
//             $('#tblAttendance').DataTable().ajax.reload();
//             alert("Attendance deleted successfully");
//         },
//         error: function () {
//             alert("Failed to delete record");
//         }
//     });
// }
// function loadEmployeeDropdown() {
//     $.ajax({
//         url: '/EmployeeAttendance/GetUsers',
//         type: 'GET',
//         success: function (data) {
//             var ddl = $('#ddlEmployees');
//             ddl.empty(); 
//             ddl.append('<option value="">-- Select Employee --</option>');

//             $.each(data, function (i, user) {
//                 ddl.append(`<option value="${user.userId}">${user.fullName}</option>`);
//             });
//         },
//         error: function () {
//             alert('Failed to load employees');
//         }
//     });
// }

// function formatTimeToDateTime(time) {
//     if (!time) return null;

//     const today = new Date().toISOString().split('T')[0];
//     return `${today}T${time}:00`;
// }


