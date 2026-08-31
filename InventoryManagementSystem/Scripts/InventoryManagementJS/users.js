$(function () {

    $("#tblUsers").DataTable();

    LoadRoles();

});

function OpenAddUser() {

    ClearUser();

    $("#modalTitle").text("Add User");

    LoadRoles(function () {

        var modal = new bootstrap.Modal(
            document.getElementById("userModal")
        );

        modal.show();

    });
}


function ClearUser() {

    $("#UserId").val("");

    $("#UserName").val("");

    $("#FullName").val("");

    $("#Email").val("");

    $("#MobileNo").val("");

    $("#CompanyRoleId").val("");

    $("#IsActive").prop("checked", true);

}


function LoadRoles(callback) {

    $.ajax({

        url: "/Role/GetRoles",

        type: "GET",

        dataType: "json",

        success: function (response) {

            $("#CompanyRoleId").empty();

            $("#CompanyRoleId").append(
                '<option value="">Select Role</option>'
            );


            $.each(response, function (i, item) {

                $("#CompanyRoleId").append(

                    '<option value="' +
                    item.CompanyRoleId +
                    '">' +
                    item.RoleName +
                    '</option>'

                );

            });


            if (callback) {

                callback();

            }

        },

        error: function (xhr, status, error) {

            console.log("Status:", xhr.status);

            console.log("Response:", xhr.responseText);

            console.log("Error:", error);

            Swal.fire(
                "Error",
                "Unable to load roles.",
                "error"
            );

        }

    });

}


function EditUser(id) {

    $.ajax({

        url: "/User/Edit",

        type: "GET",

        data: {
            id: id
        },

        dataType: "json",

        success: function (response) {

            if (!response.success) {

                Swal.fire(
                    "Error",
                    response.message,
                    "error"
                );

                return;
            }


            var data = response.data;


            $("#UserId").val(data.UserId);

            $("#UserName").val(data.UserName);

            $("#FullName").val(data.FullName);

            $("#Email").val(data.Email);

            $("#MobileNo").val(data.MobileNo);


            LoadRoles(function () {

                $("#CompanyRoleId").val(data.CompanyRoleId);

                $("#IsActive").prop(
                    "checked",
                    data.IsActive
                );


                $("#modalTitle").text("Edit User");


                var modal = new bootstrap.Modal(
                    document.getElementById("userModal")
                );

                modal.show();

            });

        },

        error: function (xhr, status, error) {

            console.log("Status:", xhr.status);

            console.log("Response:", xhr.responseText);

            console.log("Error:", error);

            Swal.fire(
                "Error",
                "Unable to load user.",
                "error"
            );

        }

    });

}


function SaveUser() {

    var userId = $("#UserId").val();

    var model = {

        UserId: $("#UserId").val(),

        UserName: $("#UserName").val(),

        Password: $("#Password").val(),

        ConfirmPassword: $("#ConfirmPassword").val(),

        FullName: $("#FullName").val(),

        CompanyRoleId: $("#CompanyRoleId").val(),

        Email: $("#Email").val(),

        MobileNo: $("#MobileNo").val(),

        IsActive: $("#IsActive").is(":checked")
    };


    var userName = $("#UserName").val().trim();

    if (userName === "") {
        Swal.fire("Validation", "Please enter User Name.", "warning");
        $("#UserName").focus();
        return;
    }

    if (!/^[a-z0-9_]+$/.test(userName)) {
        Swal.fire(
            "Validation",
            "User Name can contain only letters, numbers and underscore (_).",
            "warning"
        );

        $("#UserName").focus();
        return;
    }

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

        contentType: "application/json; charset=utf-8",

        data: JSON.stringify(model),

        success: function (response) {

            if (response.success) {

                Swal.fire(
                    "Success",
                    response.message,
                    "success"
                ).then(function () {

                    location.reload();

                });

            }
            else {

                Swal.fire(
                    "Error",
                    response.message,
                    "error"
                );

            }

        },

        error: function (xhr, status, error) {

            console.log("Status:", xhr.status);

            console.log("Response:", xhr.responseText);

            console.log("Error:", error);

            Swal.fire(
                "Error",
                "Something went wrong.",
                "error"
            );

        }

    });

}


function DeleteUser(id) {

    Swal.fire({

        title: "Are you sure?",

        text: "This user will be disabled.",

        icon: "warning",

        showCancelButton: true,

        confirmButtonText: "Yes, delete it!"

    }).then(function (result) {

        if (result.isConfirmed) {

            $.ajax({

                url: "/User/Delete",

                type: "POST",

                data: {
                    id: id
                },

                success: function (response) {

                    if (response.success) {

                        Swal.fire(
                            "Deleted",
                            response.message,
                            "success"
                        ).then(function () {

                            location.reload();

                        });

                    }
                    else {

                        Swal.fire(
                            "Error",
                            response.message,
                            "error"
                        );

                    }

                },

                error: function (xhr) {

                    console.log(xhr.responseText);

                    Swal.fire(
                        "Error",
                        "Unable to delete user.",
                        "error"
                    );

                }

            });

        }

    });

}