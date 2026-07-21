

function DeleteRole(id) {
    Swal.fire({

        title: "Are you sure?",

        text: "This Role will be Disabled.",

        icon: "warning",

        showCancelButton: true,

        confirmButtonText: "Yes"

    }).then((result) => {

        if (result.isConfirmed) {
            $.ajax({

                url: '/Role/Delete',

                type: 'POST',

                data: { id: id },

                success: function (res) {

                    if (res.success) {
                        Swal.fire(
                            "Success",
                            res.message,
                            "success"
                        ).then(() => {

                            location.reload();

                        });
                    }
                    else {
                        Swal.fire(
                            "Error",
                            res.message,
                            "error"
                        );
                    }

                }

            });
        }

    });
}

