var salesChart;
var purchaseChart;
var monthlyChart;


$(document).ready(function () {

    LoadDashboard();

    LoadRecentSales();

    LoadRecentPurchases();

    LoadLowStockProducts();

    LoadMonthlySales();

    LoadMonthlyPurchase();

    LoadMonthlyChart();


});

function LoadDashboard() {

    $.ajax({

        url: "/Dashboard/GetDashboard",

        type: "GET",

        success: function (data) {

            $("#TotalProducts").text(data.TotalProducts);

            $("#TotalCategories").text(data.TotalCategories);

            $("#TotalCustomers").text(data.TotalCustomers);

            $("#TotalSuppliers").text(data.TotalSuppliers);

            $("#TodayPurchase").text(data.TodayPurchase);

            $("#TodaySales").text(data.TodaySales);

            $("#StockValue").text(data.StockValue);

            $("#LowStockCount").text(data.LowStockCount);

        }

    });

}


function LoadRecentSales() {

    $.ajax({

        url: "/Dashboard/GetRecentSales",

        type: "GET",

        success: function (response) {

            var html = "";

            $.each(response, function (i, item) {

                html += "<tr>";

                html += "<td>" + item.InvoiceNo + "</td>";

                html += "<td>" + item.SalesDate.substring(0, 10) + "</td>";

                html += "<td>" + item.CustomerName + "</td>";

                html += "<td class='text-end'>" + item.GrandTotal + "</td>";

                html += "</tr>";

            });

            $("#tblRecentSales tbody").html(html);

        }

    });

}


function LoadRecentPurchases() {

    $.ajax({

        url: "/Dashboard/GetRecentPurchases",

        type: "GET",

        success: function (response) {

            var html = "";

            $.each(response, function (i, item) {

                html += "<tr>";

                html += "<td>" + item.InvoiceNo + "</td>";

                html += "<td>" + item.PurchaseDate.substring(0, 10) + "</td>";

                html += "<td>" + item.SupplierName + "</td>";

                html += "<td class='text-end'>" + item.GrandTotal + "</td>";

                html += "</tr>";

            });

            $("#tblRecentPurchase tbody").html(html);

        }

    });

}


function LoadLowStockProducts() {

    $.ajax({

        url: "/Dashboard/GetLowStockProducts",

        type: "GET",

        success: function (response) {

            var html = "";

            $.each(response, function (i, item) {

                html += "<tr>";

                html += "<td>" + item.ProductName + "</td>";

                html += "<td>" + item.CategoryName + "</td>";

                html += "<td class='text-center'>";

                if (item.CurrentStock <= 2) {

                    html += "<span class='badge bg-danger'>"
                        + item.CurrentStock +
                        "</span>";

                }
                else {

                    html += "<span class='badge bg-warning text-dark'>"
                        + item.CurrentStock +
                        "</span>";

                }

                html += "</td>";

                html += "<td class='text-end'>"
                    + item.PurchasePrice.toFixed(2)
                    + "</td>";

                html += "<td class='text-end'>"
                    + item.SalePrice.toFixed(2)
                    + "</td>";

                html += "</tr>";

            });

            $("#tblLowStock tbody").html(html);

        }

    });

}



function LoadMonthlySales() {

    $.ajax({

        url: "/Dashboard/GetMonthlySales",

        type: "GET",

        success: function (response) {

            var labels = [];

            var data = [];

            $.each(response, function (i, item) {

                labels.push(item.MonthName);

                data.push(item.TotalSales);

            });

            CreateSalesChart(labels, data);

        }

    });

}


function CreateSalesChart(labels, data) {

    var ctx = document.getElementById("salesChart");

    if (salesChart) {

        salesChart.destroy();

    }

    salesChart  = new Chart(ctx, {

        type: 'bar',

        data: {

            labels: labels,

            datasets: [{

                label: 'Monthly Sales',

                data: data

            }]

        },

        options: {

            responsive: true,

            maintainAspectRatio: false

        }

    });

}


function LoadMonthlyPurchase() {

    $.ajax({

        url: "/Dashboard/GetMonthlyPurchase",

        type: "GET",

        success: function (response) {

            var labels = [];

            var data = [];

            $.each(response, function (i, item) {

                labels.push(item.MonthName);

                data.push(item.TotalPurchase);

            });

            CreatePurchaseChart(labels, data);

        }

    });

}




function CreatePurchaseChart(labels, data) {

    var ctx = document.getElementById("purchaseChart");


    if (purchaseChart) {

        purchaseChart.destroy();

    }


    purchaseChart = new Chart(ctx, {

        type: 'line',

        data: {

            labels: labels,

            datasets: [{

                label: 'Monthly Purchase',

                data: data,

                fill: false

            }]

        },

        options: {

            responsive: true,

            maintainAspectRatio: false

        }

    });

}


function LoadMonthlyChart() {

    $.ajax({

        url: "/Dashboard/GetMonthlyChart",

        type: "GET",

        success: function (response) {

            var labels = [];

            var sales = [];

            var purchase = [];

            $.each(response, function (i, item) {

                labels.push(item.MonthName);

                sales.push(item.TotalSales);

                purchase.push(item.TotalPurchase);

            });

            CreateMonthlyChart(labels, sales, purchase);

        }

    });

}


function CreateMonthlyChart(labels, sales, purchase) {

    var ctx = document.getElementById("salesPurchaseChart");

    if (monthlyChart) {

        monthlyChart.destroy();

    }

    monthlyChart = new Chart(ctx, {

        type: "bar",

        data: {

            labels: labels,

            datasets: [

                {
                    label: "Sales",
                    data: sales
                },
                {
                    label: "Purchase",
                    data: purchase
                }

            ]

        },

        options: {

            responsive: true,

            maintainAspectRatio: false

        }

    });

}


