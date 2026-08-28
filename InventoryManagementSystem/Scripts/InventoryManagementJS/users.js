$(function () {

    $("#tblUsers").DataTable();

    LoadRoles();

});


function EditUser(id) {
    LoadRoles();
    var urls = '/User/Edit?id=' + id ;
    $.ajax({
        url: urls,
        type: 'GET',
        dataType: 'json',

        success: function (response) {
            if (response.success) {
                var data = response.data;
                $("#modalTitle").text("Edit User");

                $("#UserId").val(data.UserId);
                $("#FullName").val(data.FullName);
                $("#Email").val(data.Email);
                $("#MobileNo").val(data.MobileNo);

                setTimeout(function () {
                    $("#RoleId").val(data.RoleId);
                }, 200);

                $("#IsActive").prop("checked", data.IsActive);
                $("#userModal").modal("show");
            }
        },

        error: function (xhr, status, error) {

            console.log("Status:", xhr.status);
            console.log("Response:", xhr.responseText);
            console.log("Error:", error);

        }
    });
}


//function SaveUser() {
//    if (!ValidateUser())
//        return;

//    var obj =
//    {
//        CustomerId: $("#UserId").val(),

//        CustomerName: $("#UserName").val(),

//        MobileNo: $("#MobileNo").val(),

//        Email: $("#Email").val()

//        // Address: $("#Address").val()
//    };

//    $.ajax({

//        url: '/User/SaveUser',

//        type: 'POST',

//        data: obj,

//        success: function (response) {
//            if (response.success) {
//                Swal.fire(
//                    "Success",
//                    response.message,
//                    "success");

//                setTimeout(function () {

//                    location.reload();

//                }, 800);
//            }
//            else {
//                Swal.fire(
//                    "Error",
//                    response.message,
//                    "error");
//            }
//        },

//        error: function () {
//            Swal.fire(
//                "Error",
//                "Something went wrong.",
//                "error");
//        }

//    });

//}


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



function LoadRoles() {
    var urls = '/Role/GetRoles';
    $.ajax({
        url: urls,
        type: 'GET',
        dataType: 'json',

        success: function (response) {

            console.log("Roles Response:", response);

            $("#CompanyRoleId").empty();

            $("#CompanyRoleId").append(
                '<option value="">Select Role</option>'
            );

            $.each(response, function (i, item) {

                $("#CompanyRoleId").append(
                    '<option value="' + item.CompanyRoleId + '">' +
                    item.RoleName +
                    '</option>'
                );

            });
        },

        error: function (xhr, status, error) {

            console.log("Status:", xhr.status);
            console.log("Response:", xhr.responseText);
            console.log("Error:", error);

        }
    });
}

function OpenAddUser() {

    $("#modalTitle").text("Add User");

    $("#UserId").val("");
    $("#FullName").val("");
    $("#Email").val("");
    $("#MobileNo").val("");
    $("#CompanyRoleId").val("");
    $("#IsActive").prop("checked", true);

    LoadRoles();

    $("#userModal").modal("show");
}



function SaveUser() {

    var model = {
        UserId: $("#UserId").val(),
        FullName: $("#FullName").val(),
        Email: $("#Email").val(),
        MobileNo: $("#MobileNo").val(),
        RoleId: $("#RoleId").val(),
        IsActive: $("#IsActive").is(":checked")
    };

    if (model.FullName == "") {
        Swal.fire("Required", "Please enter Full Name", "warning");
        return;
    };

    if (model.Email == "") {
        Swal.fire("Required", "Please enter Email", "warning");
        return;
    };

    if (model.RoleId == "") {
        Swal.fire("Required", "Please select Role", "warning");
        return;
    };

    $.ajax({
        url: "/User/SaveUser",
        type: "POST",
        data: model,
        success: function (response) {

            if (response.success) {
                Swal.fire("Success", response.message, "success")
                    .then(function () {
                        location.reload();
                    });
            }
            else {
                Swal.fire("Error", response.message, "error");
            }
        }
    });
}


function DeleteUser(id) {

    if (confirm("Are you sure want to delete this user?")) {

        $.ajax({

            url: '/User/Delete',

            type: 'POST',

            data: { id: id },

            success: function (response) {

                if (response.success) {
                    location.reload();
                }

            }

        });

    }

}

