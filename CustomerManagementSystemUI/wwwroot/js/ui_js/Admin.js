let currentUsers = [];
let currentRoles = [];

$(document).ready(function () {

    loadAdminDashboard();

});


function loadAdminDashboard() {

    $.ajax({

        url: '/Admin/GetDashboardData',

        type: 'GET',

        dataType: 'json',

        success: function (response) {

            console.log("Admin Dashboard:", response);
            console.log("ADMIN RESPONSE:");
            console.log(JSON.stringify(response, null, 2));
            currentUsers = response || [];

            renderAdminUsers(currentUsers);
            //renderAdminUsers(response);

        },

        error: function (xhr) {

            console.error(
                "Admin Dashboard Error:",
                xhr.status,
                xhr.responseText
            );

            $("#adminTable").html(`
                <tr>
                    <td colspan="5"
                        class="text-center text-danger">
                        Unable to load dashboard data.
                    </td>
                </tr>
            `);
        }

    });

}

function renderAdminUsers(users) {

    const table = $("#adminTable");

    table.empty();

    if (!users || users.length === 0) {

        table.append(`
            <tr>
                <td colspan="6"
                    class="text-center text-muted">
                    No users found for your client.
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

        } else {

            rolesHtml = `
                <span class="text-muted">
                    No role assigned
                </span>
            `;
        }

        const statusHtml = user.isActive
            ? `<span class="badge bg-success">Active</span>`
            : `<span class="badge bg-danger">Inactive</span>`;


        table.append(`

            <tr id="user-row-${user.userId}">

                <td id="user-name-${user.userId}">
                    ${escapeHtml(user.userName)}
                </td>

                <td id="user-email-${user.userId}">
                    ${escapeHtml(user.userEmail)}
                </td>

                <td>
                    ${escapeHtml(user.clientName || "N/A")}
                </td>

                <td id="role-cell-${user.userId}">
                    ${rolesHtml}
                </td>

                <td id="status-cell-${user.userId}">
                    ${statusHtml}
                </td>

                <td id="action-cell-${user.userId}">

                    <button
                        type="button"
                        class="btn btn-sm btn-outline-primary"
                        onclick="editAdminUser(${user.userId})"
                        title="Edit User">

                        <i class="lni lni-pencil"></i>

                    </button>

                </td>

            </tr>

        `);

    });
}
//remove line 127->129 given below, <td> ${ status } </td >
//function editAdminUser(userId) {

//    const user = currentUsers.find(
//        x => Number(x.userId) === Number(userId)
//    );
//    const isActive =
//        $(`#edit-status-${userId}`).is(":checked");

//    if (!user)
//        return;

//    $(`#user-name-${userId}`).html(`
//        <input
//            type="text"
//            id="edit-name-${userId}"
//            class="form-control form-control-sm"
//            value="${escapeHtml(user.userName)}">
//    `);

//    $(`#user-email-${userId}`).html(`
//        <input
//            type="email"
//            id="edit-email-${userId}"
//            class="form-control form-control-sm"
//            value="${escapeHtml(user.userEmail)}">
//    `);

function editAdminUser(userId) {

    const user = currentUsers.find(
        x => Number(x.userId) === Number(userId)
    );

    if (!user) {

        console.error(
            "User not found:",
            userId
        );

        return;
    }

     // USER NAME
    $(`#user-name-${userId}`).html(`
        <input
            type="text"
            id="edit-name-${userId}"
            class="form-control form-control-sm"
            value="${escapeHtml(user.userName)}">
    `);

  // EMAIL
    $(`#user-email-${userId}`).html(`
        <input
            type="email"
            id="edit-email-${userId}"
            class="form-control form-control-sm"
            value="${escapeHtml(user.userEmail)}">
    `);

     // STATUS CHECKBOX
    $(`#status-cell-${userId}`).html(`

        <div class="form-check form-switch">

            <input
                class="form-check-input"
                type="checkbox"
                id="edit-status-${userId}"
                ${user.isActive ? "checked" : ""}>

            <label
                class="form-check-label"
                for="edit-status-${userId}">

                ${user.isActive ? "Active" : "Inactive"}

            </label>

        </div>

    `);

    // SAVE / CANCEL BUTTONS

    $(`#action-cell-${userId}`).html(`

        <button
            type="button"
            class="btn btn-sm btn-success me-1"
            onclick="saveAdminUser(${userId})"
            title="Save">

            <i class="lni lni-checkmark"></i>

        </button>

        <button
            type="button"
            class="btn btn-sm btn-secondary"
            onclick="cancelAdminEdit()"
            title="Cancel">

            <i class="lni lni-close"></i>

        </button>

    `);


    // Update label whenever checkbox changes
    $(`#edit-status-${userId}`).change(function () {

        const active = $(this).is(":checked");

        $(this)
            .siblings("label")
            .text(active ? "Active" : "Inactive");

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

function saveAdminUser(userId) {

    const user = currentUsers.find(
        x => Number(x.userId) === Number(userId)
    );

    if (!user)
        return;

    // NAME
    const userName =
        $(`#edit-name-${userId}`)
            .val()
            .trim();

    // EMAIL
    const userEmail =
        $(`#edit-email-${userId}`)
            .val()
            .trim();
      // ROLE
    const selectedRole =
        $(`#edit-role-${userId}`).val();

    const roleId =
        selectedRole
            ? Number(selectedRole)
            : null;

     // STATUS
    const isActive =
        $(`#edit-status-${userId}`).is(":checked");


    if (!userName) {

        alert("User name is required.");

        return;
    }


    if (!userEmail) {

        alert("Email is required.");

        return;
    }


    const dto = {

        userId: Number(userId),

        userName: userName,

        userEmail: userEmail,

        roleId: roleId,

        isActive: isActive

    };


    console.log(
        "Admin Update DTO:",
        dto
    );


    $.ajax({

        url: '/Admin/UpdateUser',

        type: 'POST',

        contentType: 'application/json',

        dataType: 'json',

        data: JSON.stringify(dto),

        success: function (response) {

            if (response.success) {

                loadAdminDashboard();

            } else {

                alert(
                    "Unable to update user."
                );
            }
        },

        error: function (xhr) {

            console.error(
                "Update User Error:",
                xhr.status,
                xhr.responseText
            );

            alert(
                "User update failed."
            );
        }

    });
}

function cancelAdminEdit() {

    renderAdminUsers(currentUsers);

}
//function saveAdminUser(userId) {

//    const user = currentUsers.find(x => Number(x.userId) === Number(userId));
//    const isActive =$(`#edit-status-${userId}`).is(":checked");
//    if (!user)
//        return;


//    const userName = $(`#edit-name-${userId}`).val().trim();


//    const userEmail = $(`#edit-email-${userId}`).val().trim();


//    if (!userName) {

//        alert("User name is required.");

//        return;
//    }


//    if (!userEmail) {

//        alert("Email is required.");

//        return;
//    }


//    // Existing role
//    let roleId = null;

//    if (
//        user.roles &&
//        user.roles.length > 0
//    ) {

//        roleId =
//            Number(user.roles[0].roleId);
//    }


//    const dto = {

//        userId: Number(userId),

//        userName: userName,

//        userEmail: userEmail,

//        roleId: roleId,

//        isActive: isActive

//        //isActive: user.isActive
//    };


//    console.log(
//        "Admin Update DTO:",
//        dto
//    );


//    $.ajax({

//        url: '/Admin/UpdateUser',

//        type: 'POST',

//        contentType: 'application/json',

//        data: JSON.stringify(dto),

//        success: function (response) {

//            if (response.success) {

//                loadAdminDashboard();

//            }
//            else {

//                alert(
//                    "Unable to update user."
//                );
//            }
//        },

//        error: function (xhr) {

//            console.error(
//                "Update User Error:",
//                xhr.status,
//                xhr.responseText
//            );

//            alert(
//                "User update failed."
//            );
//        }

//    });
//}


