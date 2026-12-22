using InventoryManagementSystem.Filters;
using InventoryManagementSystem.Models;
using InventoryManagementSystem.Models.ViewModels;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace InventoryManagementSystem.Controllers
{
    [SessionAuthorize]
    public class SalesController : BaseController
    {
        private readonly string apiUrl =  ConfigurationManager.AppSettings["InventoryWebAPI"];

        public ActionResult Index(int? id)
        {
            if (HttpContext.User.Identity.Name == null)
            {
                return RedirectToAction("Login", "Account");
            }
            ViewBag.SalesId = id ?? 0;
            return View();
        }

        public ActionResult SalesList()
        {
            return View();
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


        [HttpGet]
        public async Task<JsonResult> GetProducts()
        {
            using (HttpClient client = new HttpClient())
            {
                client.BaseAddress = new Uri(apiUrl);

                HttpResponseMessage response = await client.GetAsync("API/ProductData/GetProducts?companyId=" + CurrentCompanyId);

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();

                    var data = JsonConvert.DeserializeObject<List<Product>>(json);

                    return Json(data, JsonRequestBehavior.AllowGet);
                }

                return Json(null, JsonRequestBehavior.AllowGet);
            }
        }


        [HttpPost]
        [PermissionAuthorize("Sales", PermissionType.Add)]
        public async Task<JsonResult> SaveSales(SalesVM model)
        {
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    client.BaseAddress = new Uri(apiUrl);
                    model.CompanyId = CurrentCompanyId;
                    
                    HttpResponseMessage response;

                    if (model.SalesId == 0)
                    {
                        model.CreatedBy = CurrentUserId;
                        var json = JsonConvert.SerializeObject(model);
                        var content = new StringContent(json, Encoding.UTF8, "application/json");
                        response = await client.PostAsync("API/SalesAPI/SaveSales", content);
                    }
                    else
                    {
                        model.ModifiedBy = CurrentUserId;
                        var json = JsonConvert.SerializeObject(model);
                        var content = new StringContent(json, Encoding.UTF8, "application/json");
                        response = await client.PutAsync("API/SalesAPI/UpdateSales", content);
                    }

                    if (response.IsSuccessStatusCode)
                    {
                        return Json(new
                        {
                            success = true,
                            message = model.SalesId == 0
                                ? "Sales Saved Successfully."
                                : "Sales Updated Successfully."
                        });
                    }

                    string error = await response.Content.ReadAsStringAsync();

                    return Json(new
                    {
                        success = false,
                        message = error
                    });
                }
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }


        [HttpGet]
        public async Task<JsonResult> GetSalesById(int id)
        {
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    client.BaseAddress = new Uri(apiUrl);

                    HttpResponseMessage response = await client.GetAsync("API/SalesAPI/GetSalesById?companyId=" + CurrentCompanyId + "&id=" + id);

                    if (response.IsSuccessStatusCode)
                    {
                        var json = await response.Content.ReadAsStringAsync();

                        var data = JsonConvert.DeserializeObject<SalesVM>(json);

                        return Json(data, JsonRequestBehavior.AllowGet);
                    }

                    return Json(null, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    message = ex.Message
                }, JsonRequestBehavior.AllowGet);
            }
        }


        [HttpPost]
        [PermissionAuthorize("Sales", PermissionType.Delete)]
        public async Task<JsonResult> Delete(int id)
        {
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    client.BaseAddress = new Uri(apiUrl);

                    HttpResponseMessage response = await client.DeleteAsync("API/SalesAPI/DeleteSales?companyId=" + CurrentCompanyId + "&id=" + id + "&userId=" + CurrentUserId);

                    if (response.IsSuccessStatusCode)
                    {
                        return Json(new
                        {
                            success = true,
                            message = "Sales Deleted Successfully."
                        });
                    }

                    return Json(new
                    {
                        success = false,
                        message = "Delete Failed."
                    });
                }
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }



        [HttpGet]
        public async Task<JsonResult> GetSalesList()
        {
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    client.BaseAddress = new Uri(apiUrl);

                    HttpResponseMessage response = await client.GetAsync("API/SalesAPI/GetSalesList?companyId=" + CurrentCompanyId);

                    if (response.IsSuccessStatusCode)
                    {
                        var json = await response.Content.ReadAsStringAsync();

                        var data = JsonConvert.DeserializeObject<List<SalesListVM>>(json);

                        return Json(data, JsonRequestBehavior.AllowGet);
                    }

                    return Json(null, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    message = ex.Message
                }, JsonRequestBehavior.AllowGet);
            }
        }


        //public ActionResult PrintInvoice()
        //{
        //    return View();
        //}


        public async Task<ActionResult> PrintInvoice(int id)
        {
            using (HttpClient client = new HttpClient())
            {
                client.BaseAddress = new Uri(apiUrl);

                HttpResponseMessage response = await client.GetAsync("API/SalesAPI/GetInvoice?companyId=" + CurrentCompanyId + "&id=" + id);

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();

                    var model = JsonConvert.DeserializeObject<InvoiceVM>(json);

                    return View(model);
                }
            }

            return RedirectToAction("Index");
        }

    }
}