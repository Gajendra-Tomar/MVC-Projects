$(document).ready(function () {

    LoadSalesList();

});


function LoadSalesList() {

    $.ajax({

        url: "/Sales/GetSalesList",

        type: "GET",

        success: function (response) {

            BindTable(response);

        }

    });

}



function BindTable(data) {

    var html = "";

    $.each(data, function (i, item) {

        html += "<tr>";

        html += "<td>" + item.InvoiceNo + "</td>";

        html += "<td>" + item.SalesDateString + "</td>";

        html += "<td>" + item.CustomerName + "</td>";

        html += "<td>" + item.GrandTotal + "</td>";

        html += "<td>";

        html += "<button class='btn btn-primary btn-sm' onclick='Edit(" + item.SalesId + ")'>Edit</button> ";

        html += "<button class='btn btn-danger btn-sm' onclick='DeleteSales(" + item.SalesId + ")'>Delete</button> ";

        html += "<button class='btn btn-success btn-sm' onclick='Print(" + item.SalesId + ")'>Print</button>";

        html += "</td>";

        html += "</tr>";

    });

    $("#tblSales tbody").html(html);

}



function Edit(id) {

    window.location.href = "/Sales/Index?id=" + id;

}



function DeleteSales(id) {

    Swal.fire({

        title: 'Are you sure?',

        text: "You want to delete this Sales?",

        icon: 'warning',

        showCancelButton: true,

        confirmButtonText: 'Yes'

    }).then((result) => {

        if (result.isConfirmed) {

            $.ajax({

                url: "/Sales/Delete",

                type: "POST",

                data: { id: id },

                success: function (response) {

                    if (response.success) {

                        Swal.fire("Success",
                            response.message,
                            "success");

                        LoadSalesList();

                    }
                    else {

                        Swal.fire("Error",
                            response.message,
                            "error");

                    }

                }

            });

        }

    });

}




function Print(id) {

    window.location.href = "/Sales/Print?id=" + id;

}



