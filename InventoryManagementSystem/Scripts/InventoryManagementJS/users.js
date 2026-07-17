function EditUser(id) {
    $.ajax({

        url: '/User/Edit',

        type: 'GET',

        data: { id: id },

        success: function (response) {
            if (response.success) {
                $("#UserId").val(response.data.UserId);

                $("#UserName").val(response.data.FullName);

                $("#MobileNo").val(response.data.MobileNo);

                $("#Email").val(response.data.Email);

                // $("#Address").val(response.data.Address);

                $("#UserModal").modal('show');
            }
        }

    });

}


function SaveUser() {
    if (!ValidateUser())
        return;

    var obj =
    {
        CustomerId: $("#UserId").val(),

        CustomerName: $("#UserName").val(),

        MobileNo: $("#MobileNo").val(),

        Email: $("#Email").val()

        // Address: $("#Address").val()
    };

    $.ajax({

        url: '/User/SaveUser',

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


function ClearUser() {
    $("#UserId").val("");

    $("#UserName").val("");

    $("#MobileNo").val("");

    $("#Email").val("");

    // $("#Address").val("");
}

function ValidateUser() {
    if ($("#UserName").val().trim() == "") {
        Swal.fire(
            "Validation",
            "Please Enter User Name",
            "warning");

        $("#UserName").focus();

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

    if ($("#Email").val().trim() == "") {
        Swal.fire(
            "Validation",
            "Please Enter Mobile Number",
            "warning");

        $("#Email").focus();

        return false;
    }

    return true;
}


// function DeleteUser(id) {
//     Swal.fire({

//         title: 'Delete Customer?',

//         text: "This record will be deleted.",

//         icon: 'warning',

//         showCancelButton: true,

//         confirmButtonText: 'Yes'

//     }).then((result) => {

//         if (result.isConfirmed) {
//             $.ajax({

//                 url: '/User/Delete',

//                 type: 'POST',

//                 data: { id: id },

//                 success: function (response) {
//                     if (response.success) {
//                         Swal.fire(
//                             "Deleted",
//                             response.message,
//                             "success");

//                         setTimeout(function () {

//                             location.reload();

//                         }, 800);
//                     }
//                 }

//             });
//         }

//     });

// }
