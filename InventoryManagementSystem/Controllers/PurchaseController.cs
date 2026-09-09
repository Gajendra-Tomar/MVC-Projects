using InventoryManagementSystem.DAL;
using InventoryManagementSystem.Filters;
using InventoryManagementSystem.Models;
using InventoryManagementSystem.Models.ViewModels;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace InventoryManagementSystem.Controllers
{
    [SessionAuthorize]
    public class PurchaseController : BaseController
    {
        private readonly string apiUrl = ConfigurationManager.AppSettings["InventoryWebAPI"];
        public ActionResult Index(int? id)
        {
            ViewBag.PurchaseId = id ?? 0;

            return View();
        }


        [HttpGet]
        public async Task<JsonResult> GetSuppliers()
        {
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    client.BaseAddress = new Uri(apiUrl);

                    HttpResponseMessage response = await client.GetAsync("API/PurchaseData/GetSuppliers?companyId=" + CurrentCompanyId);

                    if (response.IsSuccessStatusCode)
                    {
                        var json = await response.Content.ReadAsStringAsync();

                        var data = JsonConvert.DeserializeObject<List<Supplier>>(json);

                        return Json(data, JsonRequestBehavior.AllowGet);
                    }

                    return Json(new List<Supplier>(), JsonRequestBehavior.AllowGet);
                }
            }
            catch
            {
                return Json(new List<Supplier>(), JsonRequestBehavior.AllowGet);
            }
        }


        [HttpGet]
        public async Task<JsonResult> GetProducts()
        {
            try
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

                    return Json(new List<Product>(), JsonRequestBehavior.AllowGet);
                }
            }
            catch
            {
                return Json(new List<Product>(), JsonRequestBehavior.AllowGet);
            }
        }


        [HttpPost]
        [PermissionAuthorize("Purchase", PermissionType.Add)]
        public async Task<JsonResult> Save(PurchaseVM model)
        {
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    client.BaseAddress = new Uri(apiUrl);
                    model.CompanyId = CurrentCompanyId;
                    
                    HttpResponseMessage response;

                    if (model.PurchaseId == 0)
                    {
                        model.CreatedBy = CurrentUserId;
                        var json = JsonConvert.SerializeObject(model);
                        var content = new StringContent(json, Encoding.UTF8, "application/json");
                        response = await client.PostAsync("API/PurchaseData/SavePurchase", content);
                    }
                    else
                    {
                        model.ModifiedBy = CurrentUserId;
                        var json = JsonConvert.SerializeObject(model);
                        var content = new StringContent(json, Encoding.UTF8, "application/json");
                        response = await client.PutAsync("API/PurchaseData/UpdatePurchase", content); // agar API HttpPut hai
                    }

                    if (response.IsSuccessStatusCode)
                    {
                        return Json(new
                        {
                            success = true,
                            message = model.PurchaseId == 0
                                ? "Purchase Saved Successfully."
                                : "Purchase Updated Successfully."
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
        public async Task<JsonResult> GetPurchaseList()
        {
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    client.BaseAddress = new Uri(apiUrl);

                    HttpResponseMessage response = await client.GetAsync("API/PurchaseData/GetPurchaseList?companyId=" + CurrentCompanyId);

                    if (response.IsSuccessStatusCode)
                    {
                        var json = await response.Content.ReadAsStringAsync();

                        var data = JsonConvert.DeserializeObject<List<PurchaseListVM>>(json);

                        return Json(data, JsonRequestBehavior.AllowGet);
                    }

                    return Json(new List<PurchaseListVM>(), JsonRequestBehavior.AllowGet);
                }
            }
            catch
            {
                return Json(new List<PurchaseListVM>(), JsonRequestBehavior.AllowGet);
            }
        }


        [HttpGet]
        public async Task<JsonResult> GetPurchaseById(int id)
        {
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    client.BaseAddress = new Uri(apiUrl);

                    HttpResponseMessage response = await client.GetAsync("API/PurchaseData/GetPurchaseById?companyId=" + CurrentCompanyId + "&id=" + id);

                    if (response.IsSuccessStatusCode)
                    {
                        var json = await response.Content.ReadAsStringAsync();

                        var data = JsonConvert.DeserializeObject<PurchaseVM>(json);

                        return Json(data, JsonRequestBehavior.AllowGet);
                    }

                    return Json(null, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(new { message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }


        [HttpPost]
        [PermissionAuthorize("Purchase", PermissionType.Delete)]
        public async Task<JsonResult> Delete(int id)
        {
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    client.BaseAddress = new Uri(apiUrl);

                    HttpResponseMessage response = await client.DeleteAsync("API/PurchaseData/DeletePurchase?companyId=" + CurrentCompanyId + "&id=" + id + "&userId=" + CurrentUserId);

                    if (response.IsSuccessStatusCode)
                    {
                        return Json(new
                        {
                            success = true,
                            message = "Purchase Deleted Successfully."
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


    }
}


