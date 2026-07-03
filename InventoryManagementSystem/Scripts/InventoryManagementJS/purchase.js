var purchaseItems = [];

$(document).ready(function () {

    LoadSuppliers();

    LoadProducts();

    CalculateAmount();

    // var purchaseId = $("#PurchaseId").val();

    // if (purchaseId > 0) {

    //     GetPurchaseById(purchaseId);

    // }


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

    if (qty <= 0) {
        Swal.fire("Please Enter Quantity");
        return;
    }

    if (rate <= 0) {
        Swal.fire("Please Enter Rate");
        return;
    }

    var item = {

        ProductId: $("#ProductId").val(),

        ProductName: $("#ProductId option:selected").text(),

        Qty: qty,

        Rate: rate,

        Amount: amount

    };

    purchaseItems.push(item);

    BindTable();

    ClearItem();
}

function BindTable() {

    var html = "";

    var grandTotal = 0;

    $.each(purchaseItems, function (index, item) {

        grandTotal += item.Amount;

        html += "<tr>";

        html += "<td style='display:none'>" + item.ProductId + "</td>";

        html += "<td>" + item.ProductName + "</td>";

        html += "<td class='text-center'>" + item.Qty + "</td>";

        html += "<td class='text-end'>" + item.Rate.toFixed(2) + "</td>";

        html += "<td class='text-end'>" + item.Amount.toFixed(2) + "</td>";

        html += "<td>";

        html += "<button type='button' class='btn btn-danger btn-sm' onclick='RemoveItem(" + index + ")'>";

        html += "Remove";

        html += "</button>";

        html += "</td>";

        html += "</tr>";

    });

    $("#tblPurchase tbody").html(html);

    $("#GrandTotal").val(grandTotal.toFixed(2));

}

function RemoveItem(index) {

    purchaseItems.splice(index, 1);

    BindTable();

}


function ClearItem() {

    $("#ProductId").val("");

    $("#Qty").val(1);

    $("#Rate").val(0);

    $("#Amount").val(0);

}


function LoadSuppliers() {

    $.ajax({

        url: '/Purchase/GetSuppliers',

        type: 'GET',

        success: function (response) {

            $("#SupplierId").empty();

            $("#SupplierId").append('<option value="">Select Supplier</option>');

            $.each(response, function (i, item) {

                $("#SupplierId").append(

                    '<option value="' + item.SupplierId + '">' +

                    item.SupplierName +

                    '</option>');

            });

        }

    });

}


function LoadProducts() {

    $.ajax({

        url: '/Purchase/GetProducts',

        type: 'GET',

        success: function (response) {

            $("#ProductId").empty();

            $("#ProductId").append('<option value="">Select Product</option>');

            $.each(response, function (i, item) {

                $("#ProductId").append(
                    '<option value="' + item.ProductId + '" data-rate="' + item.PurchasePrice + '">' +
                    item.ProductName +
                    '</option>');

            });

            var purchaseId = $("#PurchaseId").val();

            if (purchaseId > 0) {

                GetPurchaseById(purchaseId);

            }

        }

    });

}


$("#btnSavePurchase").click(function () {

    SavePurchase();

});



function SavePurchase() {

    if ($("#SupplierId").val() == "") {
        Swal.fire("Please Select Supplier");
        return;
    }

    if ($("#InvoiceNo").val().trim() == "") {
        Swal.fire("Please Enter Invoice Number");
        return;
    }

    if (purchaseItems.length == 0) {
        Swal.fire("Please Add At Least One Product");
        return;
    }

    var purchase = {

        PurchaseId: $("#PurchaseId").val(),

        SupplierId: $("#SupplierId").val(),

        InvoiceNo: $("#InvoiceNo").val(),

        PurchaseDate: $("#PurchaseDate").val(),

        GrandTotal: $("#GrandTotal").val(),

        Remarks: $("#Remarks").val(),

        PurchaseDetails: purchaseItems

    };

    $.ajax({

        url: "/Purchase/Save",

        type: "POST",

        contentType: "application/json",

        data: JSON.stringify(purchase),

        success: function (response) {

            if (response.success) {

                Swal.fire({
                    icon: "success",
                    title: "Success",
                    text: response.message
                }).then(function () {

                    ClearPurchaseForm();

                });

            }
            else {

                Swal.fire("Error", response.message, "error");

            }

        },
        error: function () {

            Swal.fire("Error", "Something went wrong.");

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


function ClearPurchaseForm() {

    $("#PurchaseId").val(0);

    $("#SupplierId").val("");

    $("#InvoiceNo").val("");

    // $("#PurchaseDate").val("");
    $("#PurchaseDate").val(new Date().toISOString().split('T')[0]);

    $("#Remarks").val("");

    $("#GrandTotal").val(0);

    purchaseItems = [];

    $("#tblPurchase tbody").html("");

    ClearItem();

}


function GetPurchaseById(id) {

    $.ajax({

        url: "/Purchase/GetPurchaseById?id=" + id,

        type: "GET",

        success: function (response) {

            BindPurchase(response);

        }

    });

}


function BindPurchase(data) {

    $("#PurchaseId").val(data.PurchaseId);

    $("#SupplierId").val(data.SupplierId);

    $("#InvoiceNo").val(data.InvoiceNo);

    $("#PurchaseDate").val(data.PurchaseDate.substring(0, 10));

    $("#Remarks").val(data.Remarks);

    purchaseItems = [];

    $.each(data.PurchaseDetails, function (i, item) {

        purchaseItems.push({

            ProductId: item.ProductId,

            ProductName: $("#ProductId option[value='" + item.ProductId + "']").text(),

            Qty: item.Qty,

            Rate: item.Rate,

            Amount: item.Amount

        });

    });

    BindTable();

}



function DeletePurchase(id) {

    Swal.fire({

        title: 'Are you sure?',

        text: "You want to delete this Purchase?",

        icon: 'warning',

        showCancelButton: true,

        confirmButtonText: 'Yes, Delete'

    }).then((result) => {

        if (result.isConfirmed) {

            DeletePurchaseData(id);

        }

    });

}


function DeletePurchaseData(id) {

    $.ajax({

        url: "/Purchase/Delete",

        type: "POST",

        data: { id: id },

        success: function (response) {

            if (response.success) {

                Swal.fire("Success", response.message, "success");

                LoadPurchaseList();

            }
            else {

                Swal.fire("Error", response.message, "error");

            }

        }

    });

}

