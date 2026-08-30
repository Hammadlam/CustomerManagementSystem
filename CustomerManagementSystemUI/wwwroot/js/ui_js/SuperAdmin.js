let currentUsers = [];
let currentRoles = [];
$(document).ready(function () {

    loadSuperAdminData();
    loadClients();
    renderUsers();
    checkMyClient();
    $("#btnAssignRole").click(function () {
        assignRole();
    });

});


//function loadSuperAdminData() {

//    $.ajax({

//        url: '/SuperAdmin/GetAllData',

//        type: 'GET',

//        success: function (response) {

//            populateUsers(response.users);

//            populateRoles(response.roles);

//            renderUsers(response.users);
//        },

//        error: function (xhr) {

//            console.error(
//                "GetAllData Error:",
//                xhr.responseText
//            );

//            alert("Unable to load Super Admin data.");
//        }
//    });
//}

function loadSuperAdminData() {
 

    $.ajax({

        url: '/SuperAdmin/GetAllData',

        type: 'GET',

        dataType: 'json',

        success: function (response) {

            console.log("Super Admin Response:", response);

            console.log("currentUsers", currentUsers, currentRoles + "currentRoles");

            currentUsers = response.users || [];

            currentRoles = response.roles || [];

            populateUsers(currentUsers);

            populateRoles(currentRoles);

            renderUsers(currentUsers);
        },

        error: function (xhr, status, error) {

            console.error("GetAllData ERROR:", xhr.responseText);

            alert(
                "GetAllData failed.\n" +
                "Status: " + xhr.status
            );
        }
    });
}

function loadClients() {

    $.ajax({

        url: '/Client/GetAll',

        type: 'GET',

        dataType: 'json',

        success: function (response) {

            console.log("Clients:", response);

            currentClients = response || [];

            populateClients(currentClients);

            //renderUsers(currentUsers);
        },

        error: function (xhr) {

            console.error(
                "Clients Load Error:",
                xhr.status,
                xhr.responseText
            );

            alert("Unable to load clients.");
        }
    });
}

function populateClients(clients) {

    const select = $("#clientSelect");

    select.empty();

    select.append(`
        <option value="">
            Select Client
        </option>
    `);

    if (!clients || clients.length === 0) {

        console.log("No clients received.");

        return;
    }

    clients.forEach(function (client) {

        select.append(`
            <option value="${client.clientId}">
                ${escapeHtml(client.clientName)}
                -
                ${escapeHtml(client.clientType || "")}
            </option>
        `);

    });
}

function populateUsers(users) {

    const select = $("#userSelect");

    select.empty();

    select.append(`
        <option value="">
            Select User
        </option>
    `);

    if (!users || users.length === 0) {

        console.log("No users received.");

        return;
    }

    users.forEach(function (user) {

        select.append(`
            <option value="${user.userId}">
                ${user.userName}
            </option>
        `);
    });
}

function populateRoles(roles) {

    const select = $("#roleSelect");

    select.empty();

    select.append(`
        <option value="">
            Select Role
        </option>
    `);

    if (!roles || roles.length === 0) {
        return;
    }

    roles.forEach(function (role) {

        select.append(`
            <option value="${role.roleId}">
                ${role.roleName}
            </option>
        `);
    });
}

//function populateUsers(users) {

//    const select = $("#userSelect");

//    select.empty();

//    select.append(
//        `<option value="">Select User</option>`
//    );

//    users.forEach(function (user) {

//        select.append(
//            `<option value="${user.userId}">
//                ${escapeHtml(user.userName)}
//            </option>`
//        );

//    });
//}

//function renderUsers(users) {

//    const table = $("#userTable");

//    table.empty();

//    if (!users || users.length === 0) {

//        table.append(`
//            <tr>
//                <td colspan="5"
//                    class="text-center text-muted">
//                    No users found
//                </td>
//            </tr>
//        `);

//        return;
//    }

//    users.forEach(function (user) {

//        let rolesHtml = "";

//        if (user.roles && user.roles.length > 0) {

//            user.roles.forEach(function (role) {

//                rolesHtml += `
//                    <span class="badge bg-primary me-1">
//                        ${escapeHtml(role)}
//                    </span>
//                `;

//            });

//        }
//        else {

//            rolesHtml = `
//                <span class="text-muted">
//                    No role assigned
//                </span>
//            `;
//        }


//        const status = user.isActive
//            ? `<span class="badge bg-success">Active</span>`
//            : `<span class="badge bg-danger">Inactive</span>`;


//        table.append(`

//            <tr>

//                <td>
//                    <strong>
//                        ${escapeHtml(user.userName)}
//                    </strong>
//                </td>

//                <td>
//                    ${escapeHtml(user.userEmail)}
//                </td>

//                <td>
//                    ${escapeHtml(user.clientType)}
//                </td>

//                <td>
//                    ${status}
//                </td>

//                <td>
//                    ${rolesHtml}
//                </td>

//            </tr>

//        `);

//    });
//}


function renderUsers(users) {

    const table = $("#userTable");

    table.empty();

    if (!users || users.length === 0) {

        table.append(`
            <tr>
                <td colspan="6"
                    class="text-center text-muted">
                    No users found
                </td>
            </tr>
        `);

        return;
    }

    users.forEach(function (user) {

        let rolesHtml = "";

        if (user.roles && user.roles.length > 0) {

            user.roles.forEach(function (role) {

                rolesHtml += `
                    <span class="badge bg-primary me-1">
                        ${escapeHtml(role.roleName)}
                    </span>
                `;

            });

        }
        else {

            rolesHtml = `
                <span class="text-muted">
                    No role assigned
                </span>
            `;
        }

        const status = user.isActive
            ? `<span class="badge bg-success">Active</span>`
            : `<span class="badge bg-danger">Inactive</span>`;

        table.append(`

            <tr id="user-row-${user.userId}">

                <td>
                    <strong>
                        ${escapeHtml(user.userName)}
                    </strong>
                </td>

                <td>
                    ${escapeHtml(user.userEmail)}
                </td>

                <td>
                    ${escapeHtml(user.clientName)}
                </td>

                <td>
                    ${status}
                </td>

                <td id="role-cell-${user.userId}">
                    ${rolesHtml}
                </td>

                <td id="action-cell-${user.userId}">

                    <button
                        type="button"
                        class="btn btn-sm btn-outline-primary"
                        onclick="editUserRole(${user.userId})">

                        <i class="lni lni-pencil"></i>

                    </button>

                </td>

            </tr>

        `);

    });
}

function editUserRole(userId) {

    const user = currentUsers.find(
        x => x.userId === userId
    );

    if (!user)
        return;

    const roleCell = $(`#role-cell-${userId}`);

    const actionCell = $(`#action-cell-${userId}`);

    let selectedRoleId = "";

    if (user.roles && user.roles.length > 0) {

        selectedRoleId = user.roles[0].roleId;
    }

    let options = `
        <option value="">
            Select Role
        </option>
    `;

    currentRoles.forEach(function (role) {

        const selected =
            role.roleId == selectedRoleId
                ? "selected"
                : "";

        options += `
            <option value="${role.roleId}"
                    ${selected}>
                ${escapeHtml(role.roleName)}
            </option>
        `;
    });

    roleCell.html(`

        <select
            id="edit-role-${userId}"
            class="form-select form-select-sm">

            ${options}

        </select>

    `);

    actionCell.html(`

        <button
            type="button"
            class="btn btn-sm btn-success me-1"
            onclick="saveUserRole(${userId})">

            <i class="lni lni-checkmark"></i>

        </button>

        <button
            type="button"
            class="btn btn-sm btn-secondary"
            onclick="cancelEdit()">

            <i class="lni lni-close"></i>

        </button>

    `);
}

function cancelEdit() {

    renderUsers(currentUsers);

}

function saveUserRole(userId) {

    const roleId = $(`#edit-role-${userId}`).val();

    if (!roleId) {

        alert("Please select a role.");

        return;
    }

    const dto = {

        userId: parseInt(userId),

        roleId: parseInt(roleId)

    };

    $.ajax({

        url: '/SuperAdmin/AssignRole',

        type: 'POST',

        contentType: 'application/json',

        data: JSON.stringify(dto),

        success: function (response) {

            if (response.success) {

                loadSuperAdminData();

            }
            else {

                alert("Unable to save role.");
            }
        },

        error: function (xhr) {

            console.error(
                "AssignRole Error:",
                xhr.responseText
            );

            alert("Role update failed.");
        }

    });
}

function assignRole() {

    const userId = parseInt($("#userSelect").val());

    const roleId = parseInt($("#roleSelect").val());

    const clientValue = $("#clientSelect").val();

    const clientId = clientValue
        ? parseInt(clientValue)
        : null;


    if (!userId) {

        alert("Please select a user.");
        return;
    }

    if (!roleId) {

        alert("Please select a role.");
        return;
    }


    const data = {

        userId: userId,

        roleId: roleId,

        clientId: clientId
    };


    console.log("Assign Role DTO:", data);


    $.ajax({

        url: '/SuperAdmin/AssignRole',

        type: 'POST',

        contentType: 'application/json',

        dataType: 'json',

        data: JSON.stringify(data),

        success: function (response) {

            if (response.success) {

                alert("Role assigned successfully.");

                loadSuperAdminData();

                $("#userSelect").val("");
                $("#roleSelect").val("");

            }
            else {

                alert("Unable to assign role.");
            }
        },

        error: function (xhr) {

            console.error(
                "AssignRole Error:",
                xhr.status,
                xhr.responseText
            );

            alert("Error while assigning role.");
        }
    });
}

function escapeHtml(value) {

    if (value === null || value === undefined)
        return "";

    return String(value)
        .replace(/&/g, "&amp;")
        .replace(/</g, "&lt;")
        .replace(/>/g, "&gt;")
        .replace(/"/g, "&quot;")
        .replace(/'/g, "&#039;");
}

function checkMyClient() {

    const clientSelect = $("#clientSelect");

    // Default: enabled
    clientSelect.prop("disabled", false);

    $.ajax({

        url: '/SuperAdmin/GetMyClient',

        type: 'GET',

        dataType: 'json',

        success: function (response) {

            console.log("My Client Response:", response);

            if (!response.success) {
                clientSelect.prop("disabled", false);

                return;
            }

            // CLIENT EXISTS
            if (
                response.hasClient === true &&
                response.clientId != null
            ) {

                clientSelect.val(response.clientId);

                clientSelect.prop("disabled", true);

                console.log(
                    "Client assigned. Dropdown disabled."
                );

            }
            else {

                // NO CLIENT
                clientSelect.val("");

                clientSelect.prop("disabled", false);

                console.log(
                    "No client assigned. Dropdown enabled."
                );
            }
        },

        error: function (xhr) {

            console.error(
                "GetMyClient Error:",
                xhr.status,
                xhr.responseText
            );

            clientSelect.prop("disabled", false);
        }
    });
}

//function checkMyClient() {

//    $.ajax({

//        url: '/SuperAdmin/GetMyClient',

//        type: 'GET',

//        dataType: 'json',

//        success: function (response) {

//            const clientSelect = $("#clientSelect");

//            if (!response.success) {

//                clientSelect.prop("disabled", true);

//                return;
//            }

//            if (response.hasClient) {

//                // Client already assigned
//                clientSelect.val(response.clientId);

//                clientSelect.prop("disabled", true);

//                console.log(
//                    "Client already assigned:",
//                    response.clientId
//                );

//            }
//            else {

//                // No client assigned
//                clientSelect.prop("disabled", false);

//                console.log(
//                    "No client assigned. Client selection enabled."
//                );
//            }
//        },

//        error: function (xhr) {

//            console.error(
//                "GetMyClient Error:",
//                xhr.status,
//                xhr.responseText
//            );

//            $("#clientSelect").prop("disabled", true);
//        }
//    });
//}
//$(document).ready(function () {
//    loadData();
//});

//function loadData() {
//    $.get('/SuperAdmin/GetAllData', function (res) {

//        // Load roles dropdown
//        $('#roleSelect').empty();
//        res.roles.forEach(r => {
//            $('#roleSelect').append(`<option value="${r.roleId}">${r.roleName}</option>`);
//        });

//        // Load users
//        let rows = '';
//        res.users.forEach(u => {
//            rows += `
//                <tr>
//                    <td>${u.userName}</td>
//                    <td>${u.userEmail}</td>
//                    <td>${u.roles.join(", ")}</td>
//                </tr>`;
//        });

//        $('#userTable').html(rows);
//    });
//}

//function assignRole() {
//    let dto = {
//        userId: parseInt($('#userId').val()),
//        roleId: parseInt($('#roleSelect').val())
//    };

//    $.ajax({
//        url: '/SuperAdmin/AssignRole',
//        method: 'POST',
//        contentType: 'application/json',
//        data: JSON.stringify(dto),
//        success: function (res) {
//            alert(res ? "Assigned" : "Already Exists");
//            loadData();
//        }
//    });
//}