using InventoryManagementWebAPIService.DAL;
using InventoryManagementWebAPIService.Models.ViewModels;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace InventoryManagementWebAPIService.Controllers
{

    [RoutePrefix("api/DashboardData")]
    public class DashboardDataController : ApiController
    {
        InventoryDBContext db = new InventoryDBContext();

        [HttpGet]
        [Route("GetDashboard")]
        public IHttpActionResult GetDashboard()
        {
            try
            {

                DashboardVM model = new DashboardVM();


                // Cards

                model.TotalProducts =
                    db.Products.Count(x => x.IsActive);


                model.TotalCategories =
                    db.Categories.Count(x => x.IsActive);


                model.TotalCustomers =
                    db.Customers.Count(x => x.IsActive);


                model.TotalSuppliers =
                    db.Suppliers.Count(x => x.IsActive);



                // Today's Purchase

                model.TodayPurchase =
                    db.Purchases
                    .Where(x => x.PurchaseDate.Date == DateTime.Today)
                    .Sum(x => (decimal?)x.GrandTotal) ?? 0;



                // Today's Sales

                model.TodaySales =
                    db.Sales
                    .Where(x => x.SalesDate.Date == DateTime.Today)
                    .Sum(x => (decimal?)x.GrandTotal) ?? 0;



                // Stock Value

                model.StockValue =
                    db.Products
                    .Sum(x => x.CurrentStock * x.PurchasePrice);



                // Low Stock

                model.LowStockCount =
                    db.Products
                    .Count(x => x.CurrentStock <= 5);



                // Recent Sales

                model.RecentSales =
                    (from s in db.Sales
                     join c in db.Customers
                     on s.CustomerId equals c.CustomerId

                     orderby s.SalesId descending

                     select new RecentSalesVM
                     {
                         SalesId = s.SalesId,
                         InvoiceNo = s.InvoiceNo,
                         SalesDate = s.SalesDate,
                         CustomerName = c.CustomerName,
                         GrandTotal = s.GrandTotal

                     }).Take(5).ToList();



                // Recent Purchase

                model.RecentPurchases =
                    (from p in db.Purchases
                     join s in db.Suppliers
                     on p.SupplierId equals s.SupplierId

                     orderby p.PurchaseId descending

                     select new RecentPurchaseVM
                     {
                         PurchaseId = p.PurchaseId,
                         InvoiceNo = p.InvoiceNo,
                         PurchaseDate = p.PurchaseDate,
                         SupplierName = s.SupplierName,
                         GrandTotal = p.GrandTotal

                     }).Take(5).ToList();



                // Low Stock Products

                model.LowStockProducts =
                    (from p in db.Products
                     join c in db.Categories
                     on p.CategoryId equals c.CategoryId

                     where p.CurrentStock <= 5

                     select new LowStockVM
                     {
                         ProductId = p.ProductId,
                         ProductName = p.ProductName,
                         CategoryName = c.CategoryName,
                         CurrentStock = p.CurrentStock,
                         PurchasePrice = p.PurchasePrice,
                         SalePrice = p.SalePrice

                     }).ToList();



                return Ok(model);

            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }

        }


        [HttpGet]
        [Route("GetRecentSales")]
        public IHttpActionResult GetRecentSales()
        {
            var data = (from s in db.Sales
                        join c in db.Customers
                        on s.CustomerId equals c.CustomerId
                        where s.IsActive
                        orderby s.SalesId descending
                        select new RecentSalesVM
                        {
                            SalesId = s.SalesId,
                            InvoiceNo = s.InvoiceNo,
                            CustomerName = c.CustomerName,
                            GrandTotal = s.GrandTotal,
                            SalesDate = s.SalesDate
                        })
                        .Take(10)
                        .ToList();

            return Ok(data);
        }


        [HttpGet]
        [Route("GetRecentPurchases")]
        public IHttpActionResult GetRecentPurchases()
        {
            var data = (from p in db.Purchases
                        join s in db.Suppliers
                        on p.SupplierId equals s.SupplierId
                        where p.IsActive
                        orderby p.PurchaseId descending
                        select new RecentPurchaseVM
                        {
                            PurchaseId = p.PurchaseId,
                            InvoiceNo = p.InvoiceNo,
                            SupplierName = s.SupplierName,
                            GrandTotal = p.GrandTotal,
                            PurchaseDate = p.PurchaseDate
                        })
                        .Take(10)
                        .ToList();

            return Ok(data);
        }


        [HttpGet]
        [Route("GetLowStockProducts")]
        public IHttpActionResult GetLowStockProducts()
        {
            try
            {
                var data = (from p in db.Products
                            join c in db.Categories
                            on p.CategoryId equals c.CategoryId
                            where p.IsActive == true
                                  && p.CurrentStock <= 5
                            orderby p.CurrentStock ascending
                            select new LowStockVM
                            {
                                ProductId = p.ProductId,
                                ProductName = p.ProductName,
                                CategoryName = c.CategoryName,
                                CurrentStock = p.CurrentStock,
                                PurchasePrice = p.PurchasePrice,
                                SalePrice = p.SalePrice
                            }).ToList();

                return Ok(data);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


        [HttpGet]
        [Route("GetMonthlySales")]
        public IHttpActionResult GetMonthlySales()
        {
            var data = db.Sales
                         .Where(x => x.IsActive)
                         .GroupBy(x => new
                         {
                             x.SalesDate.Year,
                             x.SalesDate.Month
                         })
                         .Select(x => new MonthlySalesVM
                         {
                             MonthName =
                                 x.Key.Month + "-" + x.Key.Year,

                             TotalSales =
                                 x.Sum(y => y.GrandTotal)
                         })
                         .OrderBy(x => x.MonthName)
                         .ToList();

            return Ok(data);
        }


        [HttpGet]
        [Route("GetMonthlyPurchase")]
        public IHttpActionResult GetMonthlyPurchase()
        {
            var data = db.Purchases
                         .Where(x => x.IsActive)
                         .GroupBy(x => new
                         {
                             x.PurchaseDate.Year,
                             x.PurchaseDate.Month
                         })
                         .Select(x => new MonthlyPurchaseVM
                         {
                             MonthName = x.Key.Month + "-" + x.Key.Year,

                             TotalPurchase = x.Sum(y => y.GrandTotal)
                         })
                         .OrderBy(x => x.MonthName)
                         .ToList();

            return Ok(data);
        }


        [HttpGet]
        [Route("GetMonthlyChart")]
        public IHttpActionResult GetMonthlyChart()
        {
            var months = Enumerable.Range(1, 12)
                .Select(m => new
                {
                    Month = m,
                    Year = DateTime.Now.Year
                }).ToList();

            var data = months.Select(x => new MonthlyChartVM
            {
                MonthName = new DateTime(x.Year, x.Month, 1).ToString("MMM"),

                TotalSales = db.Sales
                    .Where(s => s.IsActive
                             && s.SalesDate.Year == x.Year
                             && s.SalesDate.Month == x.Month)
                    .Sum(s => (decimal?)s.GrandTotal) ?? 0,

                TotalPurchase = db.Purchases
                    .Where(p => p.IsActive
                             && p.PurchaseDate.Year == x.Year
                             && p.PurchaseDate.Month == x.Month)
                    .Sum(p => (decimal?)p.GrandTotal) ?? 0

            }).ToList();

            return Ok(data);
        }

    }
}
