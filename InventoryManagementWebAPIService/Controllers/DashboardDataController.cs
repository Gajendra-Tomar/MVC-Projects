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
            DashboardVM model = new DashboardVM();

            model.TotalProducts = db.Products.Count(x => x.IsActive);

            model.TotalCategories = db.Categories.Count(x => x.IsActive);

            model.TotalCustomers = db.Customers.Count(x => x.IsActive);

            model.TotalSuppliers = db.Suppliers.Count(x => x.IsActive);

            model.TodayPurchase =
                db.Purchases
                .Where(x => x.PurchaseDate == DbFunctions.TruncateTime(DateTime.Now))
                .Sum(x => (decimal?)x.GrandTotal) ?? 0;

            model.TodaySales =
                db.Sales
                .Where(x => x.SalesDate == DbFunctions.TruncateTime(DateTime.Now))
                .Sum(x => (decimal?)x.GrandTotal) ?? 0;

            model.LowStockCount =
                db.Products.Count(x => x.CurrentStock <= 5);

            model.StockValue =
                db.Products.Sum(x => (decimal?)(x.CurrentStock * x.PurchasePrice)) ?? 0;

            return Ok(model);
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


    }
}
