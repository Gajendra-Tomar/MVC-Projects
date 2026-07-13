var salesItems = [];

$(document).ready(function () {

    LoadCustomers();

    LoadProducts();

    CalculateAmount();

    var salesId = $("#SalesId").val();

    if (salesId > 0) {

        GetSalesById(salesId);

    }

});


function LoadCustomers() {

    $.ajax({

        url: '/Sales/GetCustomers',

        type: 'GET',

        success: function (response) {

            $("#CustomerId").empty();

            $("#CustomerId").append('<option value="">Select Customer</option>');

            $.each(response, function (i, item) {

                $("#CustomerId").append(

                    '<option value="' + item.CustomerId + '">' +

                    item.CustomerName +

                    '</option>');

            });

        }

    });

}


function LoadProducts() {

    $.ajax({

        url: '/Sales/GetProducts',

        type: 'GET',

        success: function (response) {

            $("#ProductId").empty();

            $("#ProductId").append('<option value="">Select Product</option>');

            $.each(response, function (i, item) {

                $("#ProductId").append(

                    '<option value="' + item.ProductId +
                    '" data-rate="' + item.SalePrice +
                    '" data-stock="' + item.CurrentStock + '">' +

                    item.ProductName +

                    '</option>');

            });

        }

    });

}



$("#ProductId").change(function () {

    var rate = $("#ProductId option:selected").data("rate");

    $("#Rate").val(rate);

    CalculateAmount();

});



function CalculateAmount() {

    var qty = parseFloat($("#Qty").val()) || 0;

    var rate = parseFloat($("#Rate").val()) || 0;

    $("#Amount").val((qty * rate).toFixed(2));

}

$("#Qty,#Rate").on("keyup change", function () {

    CalculateAmount();

});


$("#btnAdd").click(function () {

    AddItem();

});


function AddItem() {

    if ($("#ProductId").val() == "") {

        Swal.fire("Please Select Product");

        return;

    }

    var qty = parseFloat($("#Qty").val()) || 0;

    var rate = parseFloat($("#Rate").val()) || 0;

    var amount = parseFloat($("#Amount").val()) || 0;

    var stock = parseFloat($("#ProductId option:selected").data("stock")) || 0;

    if (qty <= 0) {

        Swal.fire("Please Enter Quantity");

        return;

    }

    if (qty > stock) {

        Swal.fire("Stock Not Available");

        return;

    }

    var item = {

        ProductId: $("#ProductId").val(),

        ProductName: $("#ProductId option:selected").text(),

        Qty: qty,

        Rate: rate,

        Amount: amount

    };

    /*salesItems.push(item);*/

    var existing = salesItems.find(function (x) {
        return x.ProductId == item.ProductId;
    });

    if (existing != null) {


        if ((existing.Qty + qty) > stock) {
            Swal.fire("Insufficient Stock");
            return;
        }

        existing.Qty += qty;
        existing.Amount = existing.Qty * existing.Rate;

    }
    else {

        salesItems.push(item);

    }

    BindTable();

    ClearItem();

}



function BindTable() {

    var html = "";

    var grandTotal = 0;

    $.each(salesItems, function (index, item) {

        grandTotal += item.Amount;

        html += "<tr>";

        html += "<td class='productId' style='display:none'>" + item.ProductId + "</td>";

        html += "<td>" + item.ProductName + "</td>";

        html += "<td class='qty text-center'>" + item.Qty + "</td>";

        html += "<td class='rate text-end'>" + item.Rate.toFixed(2) + "</td>";

        html += "<td class='amount text-end'>" + item.Amount.toFixed(2) + "</td>";

        html += "<td>";

        html += "<button type='button' class='btn btn-danger btn-sm' onclick='RemoveItem(" + index + ")'>";

        html += "Remove";

        html += "</button>";

        html += "</td>";

        html += "</tr>";

    });

    $("#tblSales tbody").html(html);

    $("#GrandTotal").val(grandTotal.toFixed(2));

}



function RemoveItem(index) {

    salesItems.splice(index, 1);

    BindTable();

}



function ClearItem() {

    $("#ProductId").val("");

    $("#Qty").val(1);

    $("#Rate").val(0);

    $("#Amount").val(0);

}



function GetSalesById(id) {

    $.ajax({

        url: "/Sales/GetSalesById?id=" + id,

        type: "GET",

        success: function (response) {

            BindSales(response);

        }

    });

}



function BindSales(data) {

    $("#SalesId").val(data.SalesId);

    $("#CustomerId").val(data.CustomerId);

    $("#InvoiceNo").val(data.InvoiceNo);

    $("#SalesDate").val(data.SalesDate.substring(0, 10));

    $("#Remarks").val(data.Remarks);

    salesItems = [];

    $.each(data.SalesDetails, function (i, item) {

        salesItems.push({

            ProductId: item.ProductId,

            ProductName: $("#ProductId option[value='" + item.ProductId + "']").text(),

            Qty: item.Qty,

            Rate: item.Rate,

            Amount: item.Amount

        });

    });

    BindTable();

}



$("#btnSaveSales").click(function () {


    var salesDetails = [];


    $("#tblSales tbody tr").each(function () {


        var row = $(this);


        salesDetails.push({

            ProductId: parseInt(row.find(".productId").text()),

            Qty: parseInt(row.find(".qty").text()),

            Rate: parseFloat(row.find(".rate").text()),

            Amount: parseFloat(row.find(".amount").text())

        });


    });



    if ($("#CustomerId").val() == "") {

        Swal.fire(
            "Required",
            "Please select Customer",
            "warning"
        );

        return;
    }



    if (salesDetails.length == 0) {

        Swal.fire(
            "Required",
            "Please add at least one product",
            "warning"
        );

        return;
    }



    var model = {


        SalesId: parseInt($("#SalesId").val()) || 0,


        CustomerId: parseInt($("#CustomerId").val()),


        InvoiceNo: $("#InvoiceNo").val(),


        SalesDate: $("#SalesDate").val(),


        GrandTotal: parseFloat($("#GrandTotal").val()),


        Remarks: $("#Remarks").val(),


        SalesDetails: salesDetails   // <-- IMPORTANT CHANGE

    };



    console.log(model);



    $.ajax({


        url: "/Sales/SaveSales",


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
                )
                    .then(function () {

                        window.location.href = "/Sales/List";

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
                xhr.responseText,
                "error"
            );


        }


    });


});