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

    [RoutePrefix("API/DashboardData")]
    public class DashboardDataController : ApiController
    {
        InventoryDBContext db = new InventoryDBContext();

        [HttpGet]
        [Route("GetDashboard")]
        public IHttpActionResult GetDashboard(Guid companyId)
        {
            try
            {

                DashboardVM model = new DashboardVM();

                DateTime today = DateTime.Today;
                DateTime tomorrow = DateTime.Today.AddDays(1);

                // Cards
                model.TotalProducts = db.Products.Count(x => x.CompanyId == companyId && x.IsActive);

                model.TotalCategories = db.Categories.Count(x => x.CompanyId == companyId && x.IsActive);

                model.TotalCustomers = db.Customers.Count(x => x.CompanyId == companyId && x.IsActive);

                model.TotalSuppliers = db.Suppliers.Count(x => x.CompanyId == companyId && x.IsActive);


                // Today's Purchase
                model.TodayPurchase = db.Purchases.Where(x => x.CompanyId == companyId && x.PurchaseDate >= today && x.PurchaseDate < tomorrow).Sum(x => (decimal?)x.GrandTotal) ?? 0;


                // Today's Sales
                model.TodaySales = db.Sales.Where(x => x.CompanyId == companyId && x.SalesDate >= today && x.SalesDate < tomorrow).Sum(x => (decimal?)x.GrandTotal) ?? 0;


                // Stock Value
                //model.StockValue = db.Products.Any(x => x.CompanyId == companyId) ? db.Products.Where(x => x.CompanyId == companyId).Sum(x => x.CurrentStock * x.PurchasePrice) : 0;
               
                model.StockValue = db.Products.Where(x => x.CompanyId == companyId).Sum(x => (decimal?)(x.CurrentStock ?? 0) * (x.PurchasePrice ?? 0m)) ?? 0m;

                // Low Stock
                model.LowStockCount = db.Products.Count(x => x.CompanyId == companyId && x.CurrentStock <= 5);


                // Recent Sales
                model.RecentSales = (from s in db.Sales join c in db.Customers on s.CustomerId equals c.CustomerId
                     where s.CompanyId == companyId && s.IsActive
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
                model.RecentPurchases = (from p in db.Purchases join s in db.Suppliers on p.SupplierId equals s.SupplierId
                     where p.CompanyId == companyId && p.IsActive
                     orderby p.PurchaseId descending
                     select new RecentPurchaseVM
                     {
                         PurchaseId = p.PurchaseId,
                         InvoiceNo = p.InvoiceNo,
                         PurchaseDate = p.PurchaseDate,
                         SupplierName = s.SupplierName,
                         GrandTotal = p.GrandTotal ?? 0m

                     }).Take(5).ToList();



                // Low Stock Products
                model.LowStockProducts = (from p in db.Products join c in db.Categories on p.CategoryId equals c.CategoryId
                     where p.CompanyId == companyId && p.CurrentStock <= 5
                     select new LowStockVM
                     {
                         ProductId = p.ProductId,
                         ProductName = p.ProductName,
                         CategoryName = c.CategoryName,
                         CurrentStock = p.CurrentStock ?? 0,
                         PurchasePrice = p.PurchasePrice ?? 0m,
                         SalePrice = p.SalePrice ?? 0m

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
        public IHttpActionResult GetRecentSales(Guid companyId)
        {
            var data = (from s in db.Sales
                        join c in db.Customers
                        on s.CustomerId equals c.CustomerId
                        where s.CompanyId == companyId && s.IsActive
                        orderby s.SalesId descending
                        select new RecentSalesVM
                        {
                            SalesId = s.SalesId,
                            InvoiceNo = s.InvoiceNo,
                            CustomerName = c.CustomerName,
                            GrandTotal = s.GrandTotal,
                            SalesDate = s.SalesDate
                        }).Take(10).ToList();

            return Ok(data);
        }


        [HttpGet]
        [Route("GetRecentPurchases")]
        public IHttpActionResult GetRecentPurchases(Guid companyId)
        {
            var data = (from p in db.Purchases
                        join s in db.Suppliers
                        on p.SupplierId equals s.SupplierId
                        where p.CompanyId == companyId && p.IsActive
                        orderby p.PurchaseId descending
                        select new RecentPurchaseVM
                        {
                            PurchaseId = p.PurchaseId,
                            InvoiceNo = p.InvoiceNo,
                            SupplierName = s.SupplierName,
                            GrandTotal = p.GrandTotal ?? 0m,
                            PurchaseDate = p.PurchaseDate
                        }).Take(10).ToList();

            return Ok(data);
        }


        [HttpGet]
        [Route("GetLowStockProducts")]
        public IHttpActionResult GetLowStockProducts(Guid companyId)
        {
            try
            {
                var data = (from p in db.Products
                            join c in db.Categories
                            on p.CategoryId equals c.CategoryId
                            where p.CompanyId == companyId && p.IsActive == true
                                  && p.CurrentStock <= 5
                            orderby p.CurrentStock ascending
                            select new LowStockVM
                            {
                                ProductId = p.ProductId,
                                ProductName = p.ProductName,
                                CategoryName = c.CategoryName,
                                CurrentStock = p.CurrentStock ?? 0,
                                PurchasePrice = p.PurchasePrice ?? 0m,
                                SalePrice = p.SalePrice ?? 0m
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
        public IHttpActionResult GetMonthlySales(Guid companyId)
        {
            var data = db.Sales.Where(x => x.CompanyId == companyId && x.IsActive)
                         .GroupBy(x => new
                         {
                             x.SalesDate.Year,
                             x.SalesDate.Month
                         })
                         .Select(x => new MonthlySalesVM
                         {
                             MonthName = x.Key.Month + "-" + x.Key.Year,

                             TotalSales = x.Sum(y => y.GrandTotal)
                         }).OrderBy(x => x.MonthName).ToList();

            return Ok(data);
        }


        [HttpGet]
        [Route("GetMonthlyPurchase")]
        public IHttpActionResult GetMonthlyPurchase(Guid companyId)
        {
            var data = db.Purchases.Where(x => x.CompanyId == companyId && x.IsActive)
                .GroupBy(x => new
                {
                    x.PurchaseDate.Year,
                    x.PurchaseDate.Month
                })
                .OrderBy(x => x.Key.Year)
                .ThenBy(x => x.Key.Month)
                .Select(x => new MonthlyPurchaseVM
                {
                    MonthName = x.Key.Month + "-" + x.Key.Year,
                    TotalPurchase = x.Sum(y => y.GrandTotal ?? 0m)
                })
                .ToList();

            return Ok(data);
        }


        [HttpGet]
        [Route("GetMonthlyChart")]
        public IHttpActionResult GetMonthlyChart(Guid companyId)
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
                    .Where(s => s.CompanyId == companyId && s.IsActive
                             && s.SalesDate.Year == x.Year
                             && s.SalesDate.Month == x.Month)
                    .Sum(s => (decimal?)s.GrandTotal) ?? 0,

                TotalPurchase = db.Purchases
                    .Where(p => p.CompanyId == companyId && p.IsActive
                             && p.PurchaseDate.Year == x.Year
                             && p.PurchaseDate.Month == x.Month)
                    .Sum(p => (decimal?)p.GrandTotal) ?? 0

            }).ToList();

            return Ok(data);
        }

    }
}
