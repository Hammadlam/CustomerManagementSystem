let currentRoles = [];
let currentModules = [];
let currentRolePermissions = [];

$(document).ready(function () {

    // Load roles from existing SuperAdmin endpoint
    loadRoles();

    // Load Modules + SubModules dynamically
    loadModules();
    saveRolePermissions();

    // Role changed
    $("#roleSelect").change(function () {

        const roleId = parseInt($(this).val());

        if (!roleId) {

            $("#permissionContainer").html(`
                <div class="alert alert-info">
                    Please select a role to manage its permissions.
                </div>
            `);

            return;
        }

        loadRolePermissions(roleId);
    });


    // Save role permissions
    $("#savePermissionsBtn").click(function () {

        saveRolePermissions();

    });


    // Select all permissions
    $("#selectAllBtn").click(function () {

        const checkboxes =
            $(".permission-checkbox");

        if (!checkboxes.length) {
            return;
        }

        checkboxes.prop("checked", true);

        updateModuleSelectAllStates();
    });


    // Clear all permissions
    $("#clearAllBtn").click(function () {

        const checkboxes =
            $(".permission-checkbox");

        if (!checkboxes.length) {
            return;
        }

        checkboxes.prop("checked", false);

        updateModuleSelectAllStates();
    });


    // Module-level Select All
    $(document).on(
        "change",
        ".module-select-all",
        function () {

            const moduleId =
                $(this).attr("data-module-id");

            const isChecked =
                $(this).is(":checked");

            $(
                `.permission-checkbox[data-module-id="${moduleId}"]`
            ).prop(
                "checked",
                isChecked
            );
        }
    );


    // Individual permission changed
    $(document).on(
        "change",
        ".permission-checkbox",
        function () {

            updateModuleSelectAllStates();

        }
    );

});


// =====================================================
// LOAD ROLES
// Existing SuperAdmin/GetAllData endpoint
// =====================================================

function loadRoles() {

    $.ajax({

        url: "/SuperAdmin/GetAllData",

        type: "GET",

        success: function (response) {

            currentRoles =
                response.roles || [];

            let html = `
                <option value="">
                    Select Role
                </option>
            `;

            currentRoles.forEach(function (role) {

                html += `
                    <option value="${role.roleId}">
                        ${escapeHtml(role.roleName)}
                    </option>
                `;
            });

            $("#roleSelect").html(html);
        },

        error: function (xhr) {

            console.error(
                "Failed to load roles:",
                xhr.responseText
            );

            $("#roleSelect").html(`
                <option value="">
                    Failed to load roles
                </option>
            `);
        }

    });
}


// =====================================================
// LOAD MODULE TREE
// =====================================================

function loadModules() {

    $.ajax({

        url: "/RoleModulePermission/GetModuleTree",

        type: "GET",

        dataType: "json",

        success: function (response) {

            console.log(
                "Module Tree Response:",
                response
            );

            currentModules =
                Array.isArray(response)
                    ? response
                    : [];

            if (!currentModules.length) {

                $("#permissionContainer").html(`
                    <div class="alert alert-warning">
                        No active modules or sub-modules found.
                    </div>
                `);

                return;
            }

            const roleId =
                parseInt($("#roleSelect").val());

            if (roleId) {

                renderPermissions();
            }
        },

        error: function (xhr, status, error) {

            console.error(
                "Module Tree Error Status:",
                xhr.status
            );

            console.error(
                "Module Tree Error:",
                error
            );

            console.error(
                "Module Tree Response:",
                xhr.responseText
            );

            $("#permissionContainer").html(`
                <div class="alert alert-danger">
                    Failed to load modules and permissions.
                    <br>
                    Status: ${xhr.status}
                </div>
            `);
        }

    });
}


// =====================================================
// LOAD CURRENT ROLE PERMISSIONS
// =====================================================

function loadRolePermissions(roleId) {

    $.ajax({

        url:
            `/RoleModulePermission/GetByRole?roleId=${roleId}`,

        type: "GET",

        success: function (response) {

            currentRolePermissions =
                typeof response === "string"
                    ? JSON.parse(response)
                    : response;

            if (!Array.isArray(currentRolePermissions)) {

                currentRolePermissions = [];

            }

            renderPermissions();
        },

        error: function (xhr) {

            console.error(
                "Failed to load role permissions:",
                xhr.responseText
            );

            currentRolePermissions = [];

            renderPermissions();
        }

    });
}


// =====================================================
// RENDER MODULES + SUBMODULES
// Everything comes dynamically from DB/API
// =====================================================

function renderPermissions() {

    if (!currentModules.length) {

        $("#permissionContainer").html(`
            <div class="alert alert-info">
                No active modules found.
            </div>
        `);

        return;
    }

    let html = "";

    currentModules.forEach(function (module) {

        const moduleId =
            module.moduleId;

        const moduleName =
            module.moduleName || "";

        const moduleIcon =
            module.moduleIcon || "";

        const subModules =
            module.subModules || [];


        html += `
            <div class="card mb-3">

                <div class="card-header
                            d-flex
                            justify-content-between
                            align-items-center">

                    <div>

                        ${moduleIcon
                ? `<i class="${escapeHtml(moduleIcon)} me-2"></i>`
                : ""
            }

                        <strong>
                            ${escapeHtml(moduleName)}
                        </strong>

                    </div>


                    <div class="form-check">

                        <input
                            type="checkbox"
                            class="form-check-input module-select-all"
                            data-module-id="${moduleId}"
                            id="module-all-${moduleId}"
                        >

                        <label
                            class="form-check-label"
                            for="module-all-${moduleId}">

                            Select All

                        </label>

                    </div>

                </div>


                <div class="card-body">
        `;


        if (!subModules.length) {

            html += `
                <div class="text-muted">
                    No sub-modules available.
                </div>
            `;

        }
        else {

            subModules.forEach(function (subModule) {

                const subModuleId =
                    subModule.subModuleId;

                const permission =
                    currentRolePermissions.find(
                        function (item) {

                            return (
                                item.moduleId === moduleId &&
                                item.subModuleId === subModuleId
                            );

                        }
                    );


                //const isAssigned =
                //    permission &&
                //    permission.isAssigned === true;
                const isAssigned =
                    permission &&
                    (
                        permission.isAssigned === true ||
                        permission.isAssigned === 1 ||
                        permission.isAssigned === "true"
                    );

                const checked =
                    isAssigned
                        ? "checked"
                        : "";


                const subIcon =
                    subModule.iconClass || "";


                html += `
                    <div class="form-check mb-3">

                        <input
                            type="checkbox"
                            class="form-check-input permission-checkbox"
                            data-module-id="${moduleId}"
                            data-submodule-id="${subModuleId}"
                            id="permission-${moduleId}-${subModuleId}"
                            ${checked}
                        >

                        <label
                            class="form-check-label"
                            for="permission-${moduleId}-${subModuleId}">

                            ${subIcon
                        ? `<i class="${escapeHtml(subIcon)} me-2"></i>`
                        : ""
                    }

                            ${escapeHtml(subModule.subModuleName || "")}

                        </label>

                    </div>
                `;
            });
        }


        html += `
                </div>
            </div>
        `;
    });


    $("#permissionContainer").html(html);

    updateModuleSelectAllStates();
}


// =====================================================
// UPDATE MODULE "SELECT ALL" STATE
// =====================================================

function updateModuleSelectAllStates() {

    $(".module-select-all").each(function () {

        const moduleId =
            $(this).attr("data-module-id");

        const checkboxes =
            $(
                `.permission-checkbox[data-module-id="${moduleId}"]`
            );

        const total =
            checkboxes.length;

        const checked =
            checkboxes.filter(":checked").length;


        $(this).prop(
            "checked",
            total > 0 && total === checked
        );

    });
}


// =====================================================
// SAVE ROLE PERMISSIONS
// =====================================================

//async function saveRolePermissions() {

//    const roleId =
//        parseInt($("#roleSelect").val());

//    if (!roleId) {

//        alert("Please select a role.");

//        return;
//    }


//    const permissions = [];


//    $(".permission-checkbox").each(function () {

//        const $checkbox =
//            $(this);


//        permissions.push({

//            roleId: roleId,

//            moduleId:
//                parseInt(
//                    $checkbox.attr(
//                        "data-module-id"
//                    )
//                ),

//            subModuleId:
//                parseInt(
//                    $checkbox.attr(
//                        "data-submodule-id"
//                    )
//                ),

//            isAssigned:
//                $checkbox.is(":checked")

//        });

//    });


//    const data = {

//        roleId: roleId,

//        permissions: permissions

//    };


//    const saveButton =
//        $("#savePermissionsBtn");


//    try {

//        saveButton.prop(
//            "disabled",
//            true
//        );


//        const response =
//            await $.ajax({

//                url:
//                    "/RoleModulePermission/SaveBulk",

//                type: "POST",

//                contentType:
//                    "application/json; charset=utf-8",

//                dataType:
//                    "json",

//                data:
//                    JSON.stringify(data)

//            });


//        const result =
//            typeof response === "string"
//                ? JSON.parse(response)
//                : response;


//        if (result && result.success) {

//            alert(
//                "Role permissions saved successfully."
//            );

//            await loadRolePermissions(roleId);

//        }
//        else {

//            alert(
//                "Unable to save role permissions."
//            );
//        }

//    }
//    catch (error) {

//        console.error(
//            "Role permission save error:",
//            error
//        );

//        alert(
//            "Failed to save role permissions."
//        );

//    }
//    finally {

//        saveButton.prop(
//            "disabled",
//            false
//        );
//    }
//}


// =====================================================
// HTML SAFETY
// =====================================================

async function saveRolePermissions() {

    const roleId =
        parseInt($("#roleSelect").val());

    if (!roleId) {
        alert("Please select a role.");
        return;
    }

    const permissions = [];

    $(".permission-checkbox:checked").each(function () {

        const $checkbox = $(this);

        permissions.push({
            roleId: roleId,

            moduleId:
                parseInt(
                    $checkbox.attr("data-module-id")
                ),

            subModuleId:
                parseInt(
                    $checkbox.attr("data-submodule-id")
                ),

            isAssigned: true
        });

    });

    const data = {
        roleId: roleId,
        permissions: permissions
    };

    console.log("Selected permissions count:",
        permissions.length);

    console.log("Selected permissions:",
        permissions);

    const saveButton =
        $("#savePermissionsBtn");

    try {

        saveButton.prop("disabled", true);

        const response =
            await $.ajax({

                url:
                    "/RoleModulePermission/SaveBulk",

                type: "POST",

                contentType:
                    "application/json; charset=utf-8",

                dataType:
                    "json",

                data:
                    JSON.stringify(data)
            });

        const result =
            typeof response === "string"
                ? JSON.parse(response)
                : response;

        if (result && result.success) {

            alert(
                "Role permissions saved successfully."
            );

            await loadRolePermissions(roleId);
            location.reload(); 

        }
        else {

            alert(
                "Unable to save role permissions."
            );
        }

    }
    catch (error) {

        console.error(
            "Role permission save error:",
            error
        );

        alert(
            "Failed to save role permissions."
        );

    }
    finally {

        saveButton.prop("disabled", false);
    }
}
function escapeHtml(value) {

    if (value === null ||
        value === undefined) {

        return "";

    }

    return String(value)
        .replace(/&/g, "&amp;")
        .replace(/</g, "&lt;")
        .replace(/>/g, "&gt;")
        .replace(/"/g, "&quot;")
        .replace(/'/g, "&#039;");
}