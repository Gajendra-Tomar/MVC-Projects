using InventoryManagementWebAPIService.DAL;
using InventoryManagementWebAPIService.Models.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace InventoryManagementWebAPIService.Controllers
{
    [RoutePrefix("API/ReportData")]
    public class ReportDataController : ApiController
    {
        InventoryDBContext db = new InventoryDBContext();


        [HttpGet]
        [Route("GetStockReport")]
        public IHttpActionResult GetStockReport(Guid companyId)
        {
            var data = (from p in db.Products
                        join c in db.Categories
                        on p.CategoryId equals c.CategoryId
                        where p.CompanyId == companyId && p.IsActive
                        select new StockReportVM
                        {
                            ProductId = p.ProductId,
                            ProductName = p.ProductName,
                            CategoryName = c.CategoryName,
                            CurrentStock = (int) p.CurrentStock,
                            PurchasePrice = p.PurchasePrice ?? 0m,
                            SalePrice = p.SalePrice ?? 0m
                        }).ToList();

            return Ok(data);
        }


        [HttpGet]
        [Route("GetPurchaseReport")]
        public IHttpActionResult GetPurchaseReport(Guid companyId, DateTime? fromDate, DateTime? toDate, int? supplierId)
        {
            var query = from p in db.Purchases
                        join s in db.Suppliers
                        on p.SupplierId equals s.SupplierId
                        where p.CompanyId == companyId && p.IsActive
                        select new PurchaseListVM
                        {
                            PurchaseId = p.PurchaseId,
                            InvoiceNo = p.InvoiceNo,
                            SupplierName = s.SupplierName,
                            PurchaseDate = p.PurchaseDate,
                            GrandTotal = p.GrandTotal ?? 0m
                        };

            if (fromDate != null)
                query = query.Where(x => x.PurchaseDate >= fromDate);

            if (toDate != null)
                query = query.Where(x => x.PurchaseDate <= toDate);

            if (supplierId != null && supplierId > 0)
                query = query.Where(x => x.SupplierId == supplierId);

            return Ok(query.OrderByDescending(x => x.PurchaseDate).ToList());
        }



        [HttpGet]
        [Route("GetSalesReport")]
        public IHttpActionResult GetSalesReport(Guid companyId, DateTime? fromDate, DateTime? toDate, int? customerId)
        {
            var query = from s in db.Sales
                        join c in db.Customers
                        on s.CustomerId equals c.CustomerId
                        where s.CompanyId == companyId && s.IsActive
                        select new SalesReportVM
                        {
                            SalesId = s.SalesId,
                            InvoiceNo = s.InvoiceNo,
                            CustomerId = c.CustomerId,
                            CustomerName = c.CustomerName,
                            SalesDate = s.SalesDate,
                            GrandTotal = s.GrandTotal
                        };

            if (fromDate.HasValue)
                query = query.Where(x => x.SalesDate >= fromDate.Value);

            if (toDate.HasValue)
                query = query.Where(x => x.SalesDate <= toDate.Value);

            if (customerId.HasValue && customerId.Value > 0)
                query = query.Where(x => x.CustomerId == customerId.Value);

            return Ok(query.OrderByDescending(x => x.SalesDate).ToList());
        }




    }
}
