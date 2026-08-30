$(document).ready(function () {
loadClients();
});

// Save / Insert / Update
$("#btnSaveClient").click(function () {

    saveClient();

});


// Form reset
$("#btnClearClient").click(function () {

    clearClientForm();

});


function loadClients() {

    $.ajax({

        url: '/Client/GetAll',

        type: 'GET',

        success: function (response) {

            renderClients(response);
        },

        error: function () {

            alert("Unable to load clients.");
        }
    });
} 

//Insert / Update

function saveClient() {

    const dto = {

        clientId:
            $("#ClientId").val() || 0,

        clientName:
            $("#ClientName").val(),

        clientType:
            $("#ClientType").val()
    };

    $.ajax({

        url: '/Client/Save',

        type: 'POST',

        contentType: 'application/json',

        data: JSON.stringify(dto),

        success: function (response) {

            if (response.success) {

                alert("Saved Successfully");

                loadClients();
            }
            else {

                alert("Save Failed");
            }
        }
    });
}

//Edit
function editClient(id) {

    $.ajax({

        url: '/Client/GetById?id=' + id,

        type: 'GET',

        success: function (client) {

            $("#ClientId")
                .val(client.clientId);

            $("#ClientName")
                .val(client.clientName);

            $("#ClientType")
                .val(client.clientType);
        }
    });
}

//Delete
function deleteClient(id) {

    if (!confirm("Delete Client?"))
        return;

    $.ajax({

        url: '/Client/Delete?id=' + id,

        type: 'DELETE',

        success: function (response) {

            if (response.success) {

                loadClients();
            }
        }
    });
}