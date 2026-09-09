$(document).ready(function () {

    $('#tblCustomer').DataTable();

});


function ClearCustomer() {
    $("#CustomerId").val("");

    $("#CustomerName").val("");

    $("#MobileNo").val("");

    $("#Email").val("");

    $("#Address").val("");
}

function ValidateCustomer() {
    if ($("#CustomerName").val().trim() == "") {
        Swal.fire(
            "Validation",
            "Please Enter Customer Name",
            "warning");

        $("#CustomerName").focus();

        return false;
    }

    if ($("#MobileNo").val().trim() == "") {
        Swal.fire(
            "Validation",
            "Please Enter Mobile Number",
            "warning");

        $("#MobileNo").focus();

        return false;
    }

    return true;
}

function SaveCustomer() {
    if (!ValidateCustomer())
        return;

    var obj =
    {
        CustomerId: $("#CustomerId").val(),

        CustomerName: $("#CustomerName").val(),

        MobileNo: $("#MobileNo").val(),

        Email: $("#Email").val(),

        Address: $("#Address").val(),
        IsActive: $("#IsActive").is(":checked")
    };

    $.ajax({

        url: '/Customer/Save',

        type: 'POST',

        data: obj,

        success: function (response) {
            if (response.success) {
                Swal.fire(
                    "Success",
                    response.message,
                    "success");

                setTimeout(function () {

                    location.reload();

                }, 800);
            }
            else {
                Swal.fire(
                    "Error",
                    response.message,
                    "error");
            }
        },

        error: function () {
            Swal.fire(
                "Error",
                "Something went wrong.",
                "error");
        }

    });

}

function EditCustomer(id) {
    $.ajax({

        url: '/Customer/GetById',

        type: 'GET',

        data: { id: id },

        success: function (response) {
            if (response.success) {
                $("#CustomerId").val(response.data.CustomerId);

                $("#CustomerName").val(response.data.CustomerName);

                $("#MobileNo").val(response.data.MobileNo);

                $("#Email").val(response.data.Email);

                $("#Address").val(response.data.Address);

                $("#customerModal").modal('show');
            }
        }

    });

}


function DeleteCustomer(id) {
    Swal.fire({

        title: 'Delete Customer?',

        text: "This record will be deleted.",

        icon: 'warning',

        showCancelButton: true,

        confirmButtonText: 'Yes'

    }).then((result) => {

        if (result.isConfirmed) {
            $.ajax({

                url: '/Customer/Delete',

                type: 'POST',

                data: { id: id },

                success: function (response) {
                    if (response.success) {
                        Swal.fire(
                            "Deleted",
                            response.message,
                            "success");

                        setTimeout(function () {

                            location.reload();

                        }, 800);
                    }
                }

            });
        }

    });

}


