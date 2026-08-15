$(document).ready(function () {

   // loadDynamicMenu();

});


function loadDynamicMenu() {

    $.ajax({

        url: '/UserPermission/GetMenu',

        type: 'GET',

        success: function (response) {

            const menu =
                typeof response === "string"
                    ? JSON.parse(response)
                    : response;

            renderMenu(menu);
        },

        error: function (xhr) {

            console.error(
                "Menu loading failed:",
                xhr.status,
                xhr.responseText
            );

            $("#dynamicMenu").html(`
                <li class="nav-item">
                    <span class="text text-danger">
                        Unable to load menu
                    </span>
                </li>
            `);
        }

    });

}
//RenderMenu
function renderMenu(menu) {

    const container = $("#dynamicMenu");

    container.empty();

    if (!menu || menu.length === 0) {

        container.append(`
            <li class="nav-item">
                <span class="text text-muted">
                    No menu available
                </span>
            </li>
        `);

        return;
    }

    menu.forEach(function (module) {

        const moduleId = "module-" + module.moduleId;

        let html = `
            <li class="nav-item nav-item-has-children">

                <a href="#${moduleId}"
                   class="collapsed"
                   data-bs-toggle="collapse"
                   data-bs-target="#${moduleId}"
                   aria-expanded="false">

                    <span class="icon">
                        <i class="${module.moduleIcon || 'lni lni-grid-alt'}"></i>
                    </span>

                    <span class="text">
                        ${module.moduleName}
                    </span>

                    <span class="icon">
                        <i class="lni lni-chevron-down"></i>
                    </span>

                </a>

                <ul id="${moduleId}"
                    class="collapse dropdown-nav">
        `;


        if (module.subModules &&
            module.subModules.length > 0) {

            module.subModules.forEach(function (subModule) {

                html += `
                    <li>
                        <a href="${subModule.routeUrl}">

                            <span class="icon">
                                <i class="${subModule.iconClass || 'lni lni-angle-double-right'}"></i>
                            </span>

                            <span class="text">
                                ${subModule.subModuleName}
                            </span>

                        </a>
                    </li>
                `;

            });

        }


        html += `
                </ul>

            </li>
        `;

        container.append(html);

    });

}

$.ajax({
    url: '/UserPermission/GetMenu',
    type: 'GET',
    success: function (response) {

        const menu =
            typeof response === "string"
                ? JSON.parse(response)
                : response;

        renderMenu(menu);
    },
    error: function (xhr) {
        console.error(
            "Menu loading failed:",
            xhr.status,
            xhr.responseText
        );
    }
});