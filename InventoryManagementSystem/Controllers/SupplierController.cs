using InventoryManagementSystem.Filters;
using InventoryManagementSystem.Models;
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
    public class SupplierController : BaseController
    {
        private readonly string apiUrl = ConfigurationManager.AppSettings["InventoryWebAPI"];

        [HttpGet]
        //[Route("")]
        [PermissionAuthorize("Supplier", PermissionType.View)]
        public async Task<ActionResult> Index()
        {
            if (HttpContext.User.Identity.Name == null)
            {
                return RedirectToAction("Login", "Account");
            }

            using (HttpClient client = new HttpClient())
            {
                HttpResponseMessage response = await client.GetAsync(apiUrl + "API/SupplierData/GetSuppliers?companyId=" + CurrentCompanyId);

                if (response.IsSuccessStatusCode)
                {
                    var data = await response.Content.ReadAsStringAsync();
                    var suppliers = JsonConvert.DeserializeObject<List<Supplier>>(data);

                    return View(suppliers);
                }
            }

            return View(new List<Supplier>());
        }

        [HttpPost]
        [PermissionAuthorize("Supplier", PermissionType.Add)]
        public async Task<JsonResult> Save(Supplier model)
        {
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    model.CompanyId = CurrentCompanyId;
                    
                    HttpResponseMessage response;

                    if (model.SupplierId == 0)
                    {
                        model.CreatedBy = CurrentUserId;
                        var json = JsonConvert.SerializeObject(model);
                        var content = new StringContent(json, Encoding.UTF8, "application/json");
                        response = await client.PostAsync(apiUrl + "API/SupplierData/AddSupplier", content);
                    }
                    else
                    {
                        model.ModifiedBy = CurrentUserId;
                        var json = JsonConvert.SerializeObject(model);
                        var content = new StringContent(json, Encoding.UTF8, "application/json");
                        response = await client.PutAsync(apiUrl + "API/SupplierData/UpdateSupplier", content);
                    }

                    if (response.IsSuccessStatusCode)
                    {
                        return Json(new
                        {
                            success = true,
                            message = "Supplier Saved Successfully."
                        });
                    }

                    return Json(new
                    {
                        success = false,
                        message = "API Error."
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

        [HttpPost]
        [PermissionAuthorize("Supplier", PermissionType.Delete)]
        public async Task<JsonResult> Delete(int id)
        {
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    HttpResponseMessage response = await client.DeleteAsync(apiUrl + "API/SupplierData/DeleteSupplier?companyId=" + CurrentCompanyId + "&id=" + id + "&userId=" + CurrentUserId);

                    if (response.IsSuccessStatusCode)
                    {
                        return Json(new
                        {
                            success = true,
                            message = "Supplier Deleted Successfully."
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