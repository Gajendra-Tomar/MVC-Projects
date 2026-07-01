$(document).ready(function () {

    LoadPurchaseList();

});


function LoadPurchaseList() {

    $.ajax({

        url: "/Purchase/GetPurchaseList",

        type: "GET",

        success: function (response) {

            BindPurchaseList(response);

        }

    });

}


function BindPurchaseList(data) {

    var html = "";

    $.each(data, function (i, item) {

        html += "<tr>";

        html += "<td>" + item.InvoiceNo + "</td>";

        html += "<td>" + item.SupplierName + "</td>";

        html += "<td>" + item.PurchaseDate.substring(0, 10) + "</td>";

        html += "<td class='text-end'>" + item.GrandTotal + "</td>";

        html += "<td>";

        html += "<button class='btn btn-warning btn-sm' onclick='EditPurchase(" + item.PurchaseId + ")'>";
        html += "<i class='fa fa-edit'></i> Edit";
        html += "</button>";

        html += "<button class='btn btn-danger btn-sm' onclick='DeletePurchase(" + item.PurchaseId + ")'>Delete</button>";

        html += "</td>";

        html += "</tr>";

    });

    $("#tblPurchaseList tbody").html(html);

}


function EditPurchase(id) {

    window.location.href = "/Purchase/Index?id=" + id;

}



