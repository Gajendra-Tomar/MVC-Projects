$(function () {

    $("#tblUsers").DataTable();

});


/* =========================
   ADD USER
========================= */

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


/* =========================
   CLEAR USER
========================= */

function ClearUser() {

    $("#UserId").val("");

    $("#UserName").val("");

    $("#Password").val("");

    $("#ConfirmPassword").val("");

    $("#FullName").val("");

    $("#Email").val("");

    $("#MobileNo").val("");

    $("#CompanyRoleId").val("");

    $("#IsActive").prop("checked", true);
}


/* =========================
   LOAD ROLES
========================= */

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


/* =========================
   EDIT USER
========================= */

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

            $("#Password").val("");
            $("#ConfirmPassword").val("");

            $("#divIDPassword").hide();
            $("#divIDConfirmPassword").hide();

            LoadRoles(function () {

                $("#CompanyRoleId").val(data.CompanyRoleId);

                $("#IsActive").prop("checked", data.IsActive);

                $("#modalTitle").text("Edit User");
                $("#btnSaveUpdateUser").text("Update User");

                var modal = new bootstrap.Modal(document.getElementById("userModal"));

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


/* =========================
   SAVE USER
========================= */

function SaveUser() {

    var userId = $("#UserId").val();

    var userName = $("#UserName").val().trim();

    var password = $("#Password").val();

    var confirmPassword = $("#ConfirmPassword").val();

    var fullName = $("#FullName").val().trim();

    var companyRoleId = $("#CompanyRoleId").val();

    var email = $("#Email").val().trim();

    var mobileNo = $("#MobileNo").val().trim();

    var isActive = $("#IsActive").is(":checked");


    /* =========================
       USERNAME VALIDATION
    ========================= */

    if (userName === "") {

        Swal.fire(
            "Validation",
            "Please enter User Name.",
            "warning"
        );

        $("#UserName").focus();

        return;
    }


    if (!/^[a-zA-Z0-9_]+$/.test(userName)) {

        Swal.fire(
            "Validation",
            "User Name can contain only letters, numbers and underscore (_). Spaces are not allowed.",
            "warning"
        );

        $("#UserName").focus();

        return;
    }


    /* =========================
       PASSWORD VALIDATION
    ========================= */

    // Add User ke time password required
    if (userId === "" && password === "") {

        Swal.fire(
            "Validation",
            "Please enter Password.",
            "warning"
        );

        $("#Password").focus();

        return;
    }


    // Password enter kiya hai to format check hoga
    if (password !== "") {

        var passwordRegex = /^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^A-Za-z0-9]).{8,16}$/;

        if (!passwordRegex.test(password)) {

            Swal.fire(
                "Validation",
                "Password must be 8-16 characters and contain at least one uppercase letter, one lowercase letter, one number and one special character.",
                "warning"
            );

            $("#Password").focus();

            return;
        }


        if (confirmPassword === "") {

            Swal.fire(
                "Validation",
                "Please enter Confirm Password.",
                "warning"
            );

            $("#ConfirmPassword").focus();

            return;
        }


        if (password !== confirmPassword) {

            Swal.fire(
                "Validation",
                "Password and Confirm Password do not match.",
                "warning"
            );

            $("#ConfirmPassword").focus();

            return;
        }

    }


    /* =========================
       FULL NAME
    ========================= */

    if (fullName === "") {

        Swal.fire(
            "Required",
            "Please enter Full Name.",
            "warning"
        );

        $("#FullName").focus();

        return;
    }


    /* =========================
       EMAIL
    ========================= */

    if (email === "") {

        Swal.fire(
            "Required",
            "Please enter Email.",
            "warning"
        );

        $("#Email").focus();

        return;
    }


    /* =========================
       ROLE
    ========================= */

    if (companyRoleId === "") {

        Swal.fire(
            "Required",
            "Please select Role.",
            "warning"
        );

        $("#CompanyRoleId").focus();

        return;
    }


    /* =========================
       MODEL
    ========================= */

    var model = {

        //UserId: userId,

        UserName: userName,

        Password: password,

        ConfirmPassword: confirmPassword,

        FullName: fullName,

        CompanyRoleId: parseInt(companyRoleId),

        Email: email,

        MobileNo: mobileNo,

        IsActive: isActive

    };


    console.log("User Model:", model);


    /* =========================
       AJAX SAVE
    ========================= */

    $.ajax({

        url: "/User/SaveUser",

        type: "POST",

        contentType: "application/json; charset=utf-8",

        dataType: "json",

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

            var message = "Something went wrong.";

            try {

                var response = JSON.parse(xhr.responseText);

                if (response.Message) {
                    message = response.Message;
                }
                else if (response.message) {
                    message = response.message;
                }
            }
            catch (e) {

                console.log("Unable to parse API error.");
            }

            Swal.fire(
                "Error",
                message,
                "error"
            );

        }

    });

}


function UpdateUser() {

    var userId = $("#UserId").val();

    var userName = $("#UserName").val().trim();

    var fullName = $("#FullName").val().trim();

    var companyRoleId = $("#CompanyRoleId").val();

    var email = $("#Email").val().trim();

    var mobileNo = $("#MobileNo").val().trim();

    var isActive = $("#IsActive").is(":checked");


    /* =========================
       USERNAME VALIDATION
    ========================= */

    if (userName === "") {

        Swal.fire(
            "Validation",
            "Please enter User Name.",
            "warning"
        );

        $("#UserName").focus();

        return;
    }


    if (!/^[a-zA-Z0-9_]+$/.test(userName)) {

        Swal.fire(
            "Validation",
            "User Name can contain only letters, numbers and underscore (_). Spaces are not allowed.",
            "warning"
        );

        $("#UserName").focus();

        return;
    }

    /* =========================
       FULL NAME
    ========================= */

    if (fullName === "") {

        Swal.fire(
            "Required",
            "Please enter Full Name.",
            "warning"
        );

        $("#FullName").focus();

        return;
    }


    /* =========================
       EMAIL
    ========================= */

    if (email === "") {

        Swal.fire(
            "Required",
            "Please enter Email.",
            "warning"
        );

        $("#Email").focus();

        return;
    }


    /* =========================
       ROLE
    ========================= */

    if (companyRoleId === "") {

        Swal.fire(
            "Required",
            "Please select Role.",
            "warning"
        );

        $("#CompanyRoleId").focus();

        return;
    }


    /* =========================
       MODEL
    ========================= */

    var model = {

        UserId: userId,

        UserName: userName,      

        FullName: fullName,

        CompanyRoleId: parseInt(companyRoleId),

        Email: email,

        MobileNo: mobileNo,

        IsActive: isActive

    };


    console.log("User Model:", model);


    /* =========================
       AJAX SAVE
    ========================= */

    $.ajax({

        url: "/User/UpdateUser",

        type: "POST",

        contentType: "application/json; charset=utf-8",

        dataType: "json",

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

            var message = "Something went wrong.";

            try {

                var response = JSON.parse(xhr.responseText);

                if (response.Message) {
                    message = response.Message;
                }
                else if (response.message) {
                    message = response.message;
                }
            }
            catch (e) {

                console.log("Unable to parse API error.");
            }

            Swal.fire(
                "Error",
                message,
                "error"
            );

        }

    });

}


/* =========================
   DELETE USER
========================= */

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