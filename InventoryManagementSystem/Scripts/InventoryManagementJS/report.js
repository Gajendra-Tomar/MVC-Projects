$(document).ready(function () {

    if ($("#tblStock").length > 0) {

        LoadStockReport();
    }
    

    // only load purchase report if filter page
    if ($("#tblPurchaseReport").length > 0) {
        LoadReport();
    }

    if ($("#tblSalesReport").length > 0) {

        LoadSalesReport();

    }

    if ($("#customerId").length > 0) {

        LoadCustomers();

    }


});


function ajaxGet(url, data, callback) {

    $.ajax({
        url: url,
        type: "GET",
        data: data,
        success: callback
    });

}


function LoadStockReport() {

    $.ajax({
        url: "/Report/GetStockReport",
        type: "GET",
        success: function (response) {

            var html = "";

            $.each(response, function (i, item) {

                var stockValue = item.CurrentStock * item.PurchasePrice;

                html += "<tr>";

                html += "<td>" + item.ProductName + "</td>";
                html += "<td>" + item.CategoryName + "</td>";
                html += "<td>" + item.CurrentStock + "</td>";
                html += "<td>" + item.PurchasePrice + "</td>";
                html += "<td>" + item.SalePrice + "</td>";
                html += "<td>" + stockValue.toFixed(2) + "</td>";

                html += "</tr>";

            });

            $("#tblStock tbody").html(html);
        }
    });
}



function LoadReport() {

    var fromDate = $("#fromDate").val();
    var toDate = $("#toDate").val();
    var supplierId = $("#supplierId").val();

    $.ajax({
        url: "/Report/GetPurchaseReport",
        type: "GET",
        data: {
            fromDate: fromDate,
            toDate: toDate,
            supplierId: supplierId
        },
        success: function (response) {

            var html = "";

            $.each(response, function (i, item) {

                html += "<tr>";
                html += "<td>" + item.InvoiceNo + "</td>";
                html += "<td>" + (item.PurchaseDate ? item.PurchaseDate.substring(0, 10) : "") + "</td>";
                html += "<td>" + item.SupplierName + "</td>";
                html += "<td>" + item.GrandTotal + "</td>";
                html += "</tr>";

            });

            $("#tblPurchaseReport tbody").html(html);
        }
    });
}



function LoadSalesReport() {

    $.ajax({

        url: "/Report/GetSalesReport",

        type: "GET",

        data: {

            fromDate: $("#fromDate").val(),

            toDate: $("#toDate").val(),

            customerId: $("#customerId").val()

        },

        success: function (response) {

            var html = "";

            $.each(response, function (i, item) {

                html += "<tr>";

                html += "<td>" + item.InvoiceNo + "</td>";

                html += "<td>" + item.SalesDate.substring(0, 10) + "</td>";

                html += "<td>" + item.CustomerName + "</td>";

                html += "<td>" + item.GrandTotal + "</td>";

                html += "</tr>";

            });

            $("#tblSalesReport tbody").html(html);

        }

    });

}



function LoadCustomers() {

    $.ajax({

        url: "/Report/GetCustomers",

        type: "GET",

        success: function (response) {

            $("#customerId").empty();

            $("#customerId").append('<option value="0">All Customer</option>');

            $.each(response, function (i, item) {

                $("#customerId").append(
                    '<option value="' + item.CustomerId + '">' +
                    item.CustomerName +
                    '</option>'
                );

            });

        }

    });

}



function ExportPurchaseExcel() {

    var fromDate = $("#fromDate").val();

    var toDate = $("#toDate").val();

    var supplierId = $("#supplierId").val();

    window.location = "/Report/ExportPurchaseExcel?fromDate=" + fromDate + "&toDate=" + toDate + "&supplierId=" + supplierId;

}


function ExportPurchasePdf() {

    var fromDate = $("#fromDate").val();
    var toDate = $("#toDate").val();
    var supplierId = $("#supplierId").val();

    window.location = "/Report/ExportPurchasePdf?fromDate=" + fromDate + "&toDate=" + toDate + "&supplierId=" + supplierId;



}

function ExportSalesExcel() {

    var fromDate = $("#fromDate").val();

    var toDate = $("#toDate").val();

    var customerId = $("#customerId").val();


    window.location =
        "/Report/ExportSalesExcel?fromDate="
        + fromDate
        + "&toDate="
        + toDate
        + "&customerId="
        + customerId;

}


function ExportStockExcel() {

    window.location = "/Report/ExportStockExcel";

}


function ExportSalesPdf() {

    var fromDate = $("#fromDate").val();

    var toDate = $("#toDate").val();

    var customerId = $("#customerId").val();


    window.location =
        "/Report/ExportSalesPdf?fromDate="
        + fromDate
        + "&toDate="
        + toDate
        + "&customerId="
        + customerId;

}


function ExportStockPdf() {
    window.location = "/Report/ExportStockPdf";
}

