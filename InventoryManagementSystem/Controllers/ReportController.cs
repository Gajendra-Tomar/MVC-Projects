using ClosedXML.Excel;
using InventoryManagementSystem.Models;
using InventoryManagementSystem.Models.ViewModels;
using Newtonsoft.Json;
using Rotativa;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace InventoryManagementSystem.Controllers
{
    [SessionAuthorize]
    public class ReportController : BaseController
    {
        String apiUrl = ConfigurationManager.AppSettings["InventoryWebAPI"];
        // GET: Report
        public ActionResult Index()
        {
            if (HttpContext.User.Identity.Name == null)
            {
                return RedirectToAction("Login", "Account");
            }
            return View();
        }

        public ActionResult StockReport()
        {
            return View();
        }

        [HttpGet]
        public async Task<JsonResult> GetStockReport()
        {
            using (HttpClient client = new HttpClient())
            {
                client.BaseAddress = new Uri(apiUrl);

                HttpResponseMessage response = await client.GetAsync("API/ReportData/GetStockReport?companyId=" + CurrentCompanyId);

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();

                    var data = JsonConvert.DeserializeObject<List<StockReportVM>>(json);

                    return Json(data, JsonRequestBehavior.AllowGet);
                }

                return Json(null, JsonRequestBehavior.AllowGet);
            }
        }


        public ActionResult PurchaseReport()
        {
            return View();
        }

        [HttpGet]
        public async Task<JsonResult> GetPurchaseReport(DateTime? fromDate, DateTime? toDate, int? supplierId)
        {
            using (HttpClient client = new HttpClient())
            {
                client.BaseAddress = new Uri(apiUrl);

                //string url = $"API/ReportData/GetPurchaseReport?fromDate={fromDate}&toDate={toDate}&supplierId={supplierId}";
                string url = $"API/ReportData/GetPurchaseReport?companyId=" + CurrentCompanyId + "&fromDate=" + fromDate + "&toDate=" + toDate + "&supplierId=" + supplierId ;

                HttpResponseMessage response = await client.GetAsync(url);

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();

                    var data = JsonConvert.DeserializeObject<List<PurchaseListVM>>(json);

                    return Json(data, JsonRequestBehavior.AllowGet);
                }

                return Json(null, JsonRequestBehavior.AllowGet);
            }
        }


        public ActionResult SalesReport()
        {
            return View();
        }

        [HttpGet]
        public async Task<JsonResult> GetSalesReport(DateTime? fromDate, DateTime? toDate, int? customerId)
        {
            using (HttpClient client = new HttpClient())
            {
                client.BaseAddress = new Uri(apiUrl);

                string url = $"API/ReportData/GetSalesReport?companyId=" + CurrentCompanyId + "&fromDate=" + fromDate + "&toDate=" + toDate + "&customerId=" + customerId;

                HttpResponseMessage response = await client.GetAsync(url);

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();

                    var data = JsonConvert.DeserializeObject<List<SalesReportVM>>(json);

                    return Json(data, JsonRequestBehavior.AllowGet);
                }

                return Json(null, JsonRequestBehavior.AllowGet);
            }
        }


        [HttpGet]
        public async Task<JsonResult> GetCustomers()
        {
            using (HttpClient client = new HttpClient())
            {
                client.BaseAddress = new Uri(apiUrl);

                HttpResponseMessage response = await client.GetAsync("API/CustomerData/GetCustomers?companyId=" + CurrentCompanyId);

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();

                    var data = JsonConvert.DeserializeObject<List<Customer>>(json);

                    return Json(data, JsonRequestBehavior.AllowGet);
                }

                return Json(null, JsonRequestBehavior.AllowGet);
            }
        }


        public async Task<ActionResult> ExportPurchaseExcel(DateTime? fromDate, DateTime? toDate, int? supplierId)
        {
            using (HttpClient client = new HttpClient())
            {
                client.BaseAddress = new Uri(apiUrl);

                string url = $"API/ReportData/GetPurchaseReport?companyId=" + CurrentCompanyId + "&fromDate=" + fromDate + "&toDate=" + toDate + "&supplierId=" + supplierId;

                HttpResponseMessage response = await client.GetAsync(url);

                if (!response.IsSuccessStatusCode)
                {
                    return RedirectToAction("PurchaseReport");
                }

                var json = await response.Content.ReadAsStringAsync();

                //var data = JsonConvert.DeserializeObject<List<PurchaseReportVM>>(json); // isme PurchaseReportVM model ki jagah PurchaseListVM bnaya he with same propoerty
                var data = JsonConvert.DeserializeObject<List<PurchaseListVM>>(json);

                using (XLWorkbook wb = new XLWorkbook())
                {
                    var ws = wb.Worksheets.Add("Purchase Report");

                    ws.Cell(1, 1).Value = "Invoice No";
                    ws.Cell(1, 2).Value = "Purchase Date";
                    ws.Cell(1, 3).Value = "Supplier";
                    ws.Cell(1, 4).Value = "Grand Total";

                    int row = 2;

                    foreach (var item in data)
                    {
                        ws.Cell(row, 1).Value = item.InvoiceNo;
                        ws.Cell(row, 2).Value = item.PurchaseDate.ToString("dd-MM-yyyy");
                        ws.Cell(row, 3).Value = item.SupplierName;
                        ws.Cell(row, 4).Value = item.GrandTotal;

                        row++;
                    }

                    using (MemoryStream stream = new MemoryStream())
                    {
                        wb.SaveAs(stream);

                        return File(
                            stream.ToArray(),
                            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                            "PurchaseReport.xlsx");
                    }
                }
            }
        }

        public ActionResult PurchasePdf()
        {
            return View();
        }


        public async Task<ActionResult> ExportPurchasePdf(DateTime? fromDate, DateTime? toDate, int? supplierId)
        {
            using (HttpClient client = new HttpClient())
            {
                client.BaseAddress = new Uri(apiUrl);

                string url = $"API/ReportData/GetPurchaseReport?companyId=" + CurrentCompanyId + "&fromDate=" + fromDate + "&toDate=" + toDate + "&supplierId=" + supplierId;

                HttpResponseMessage response = await client.GetAsync(url);

                if (!response.IsSuccessStatusCode)
                {
                    return RedirectToAction("PurchaseReport");
                }

                var json = await response.Content.ReadAsStringAsync();


                var data = JsonConvert.DeserializeObject<List<PurchaseListVM>>(json);

                return new ViewAsPdf("PurchasePdf", data)
                {

                    FileName = "PurchaseReport.pdf"

                };
            }
        }


        public ActionResult SalesPdf()
        {
            return View();
        }


        public async Task<ActionResult> ExportSalesPdf(DateTime? fromDate, DateTime? toDate, int? customerId)
        {

            using (HttpClient client = new HttpClient())
            {

                client.BaseAddress = new Uri(apiUrl);

                string url = $"API/ReportData/GetSalesReport?companyId=" + CurrentCompanyId + "&fromDate=" + fromDate + "&toDate=" + toDate + "&customerId=" + customerId;

                HttpResponseMessage response = await client.GetAsync(url);

                if (!response.IsSuccessStatusCode)
                {
                    return RedirectToAction("SalesReport");
                }

                var json = await response.Content.ReadAsStringAsync();

                var data = JsonConvert.DeserializeObject<List<SalesReportVM>>(json);

                return new ViewAsPdf("SalesPdf", data)
                {
                    FileName = "SalesReport.pdf"
                };

            }

        }

        public async Task<ActionResult> ExportSalesExcel(DateTime? fromDate, DateTime? toDate, int? customerId)
        {
            using (HttpClient client = new HttpClient())
            {
                client.BaseAddress = new Uri(apiUrl);

                string url = $"API/ReportData/GetSalesReport?companyId=" + CurrentCompanyId + "&fromDate=" + fromDate + "&toDate=" + toDate + "&customerId=" + customerId;

                HttpResponseMessage response = await client.GetAsync(url);

                if (!response.IsSuccessStatusCode)
                {
                    return RedirectToAction("SalesReport");
                }

                var json = await response.Content.ReadAsStringAsync();

                var data = JsonConvert.DeserializeObject<List<SalesReportVM>>(json);

                using (XLWorkbook wb = new XLWorkbook())
                {

                    var ws = wb.Worksheets.Add("Sales Report");

                    ws.Cell(1, 1).Value = "Invoice No";
                    ws.Cell(1, 2).Value = "Sales Date";
                    ws.Cell(1, 3).Value = "Customer";
                    ws.Cell(1, 4).Value = "Grand Total";

                    int row = 2;

                    foreach (var item in data)
                    {
                        ws.Cell(row, 1).Value = item.InvoiceNo;
                        ws.Cell(row, 2).Value = item.SalesDate.ToString("dd-MM-yyyy");
                        ws.Cell(row, 3).Value = item.CustomerName;
                        ws.Cell(row, 4).Value = item.GrandTotal;

                        row++;
                    }

                    using (MemoryStream stream = new MemoryStream())
                    {
                        wb.SaveAs(stream);

                        return File(
                            stream.ToArray(),
                            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                            "SalesReport.xlsx");
                    }

                }

            }
        }

        public ActionResult StockPdf()
        {
            return View();
        }


        public async Task<ActionResult> ExportStockPdf()
        {
            using (HttpClient client = new HttpClient())
            {
                client.BaseAddress = new Uri(apiUrl);

                HttpResponseMessage response = await client.GetAsync("API/ReportData/GetStockReport?companyId=" + CurrentCompanyId);

                if (!response.IsSuccessStatusCode)
                {
                    return RedirectToAction("StockReport");
                }

                var json = await response.Content.ReadAsStringAsync();

                var data = JsonConvert.DeserializeObject<List<StockReportVM>>(json);

                return new ViewAsPdf("StockPdf", data)
                {
                    FileName = "StockReport.pdf"
                };

            }
        }


        public async Task<ActionResult> ExportStockExcel()
        {
            using (HttpClient client = new HttpClient())
            {
                client.BaseAddress = new Uri(apiUrl);

                HttpResponseMessage response = await client.GetAsync("API/ReportData/GetStockReport?companyId=" + CurrentCompanyId);

                if (!response.IsSuccessStatusCode)
                {
                    return RedirectToAction("StockReport");
                }

                var json = await response.Content.ReadAsStringAsync();

                var data = JsonConvert.DeserializeObject<List<StockReportVM>>(json);

                using (XLWorkbook wb = new XLWorkbook())
                {

                    var ws = wb.Worksheets.Add("Stock Report");

                    ws.Cell(1, 1).Value = "Product";
                    ws.Cell(1, 2).Value = "Category";
                    ws.Cell(1, 3).Value = "Stock";
                    ws.Cell(1, 4).Value = "Purchase Price";
                    ws.Cell(1, 5).Value = "Sale Price";
                    ws.Cell(1, 6).Value = "Stock Value";

                    int row = 2;

                    foreach (var item in data)
                    {
                        ws.Cell(row, 1).Value = item.ProductName;
                        ws.Cell(row, 2).Value = item.CategoryName;
                        ws.Cell(row, 3).Value = item.CurrentStock;
                        ws.Cell(row, 4).Value = item.PurchasePrice;
                        ws.Cell(row, 5).Value = item.SalePrice;
                        ws.Cell(row, 6).Value =
                            item.CurrentStock * item.PurchasePrice;

                        row++;
                    }

                    using (MemoryStream stream = new MemoryStream())
                    {
                        wb.SaveAs(stream);

                        return File(
                            stream.ToArray(),
                            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                            "StockReport.xlsx");
                    }

                }

            }
        }




    }
}