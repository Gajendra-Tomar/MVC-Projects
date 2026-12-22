using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;
using InventoryManagementSystem.DAL;
using InventoryManagementSystem.Filters;
using InventoryManagementSystem.Models;
using Newtonsoft.Json;

namespace InventoryManagementSystem.Controllers
{
    [SessionAuthorize]
    public class CustomerController : BaseController
    {
        private readonly string apiUrl = ConfigurationManager.AppSettings["InventoryWebAPI"];

        [HttpGet]
        [PermissionAuthorize("Customer", PermissionType.View)]
        public async Task<ActionResult> Index()
        {
            if (HttpContext.User.Identity.Name == null)
            {
                return RedirectToAction("Login", "Account");
            }

            try
            {
                using (HttpClient client = new HttpClient())
                {
                    HttpResponseMessage response = await client.GetAsync(apiUrl + "API/CustomerData/GetCustomers?companyId=" + CurrentCompanyId);

                    if (!response.IsSuccessStatusCode)
                    {
                        return View(new List<Customer>());
                    }

                    var data = await response.Content.ReadAsStringAsync();
                    var customers = JsonConvert.DeserializeObject<List<Customer>>(data);
                    return View(customers);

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
        [PermissionAuthorize("Customer", PermissionType.Add)]
        public async Task<JsonResult> Save(Customer model)
        {
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    model.CompanyId = CurrentCompanyId;
                    
                    HttpResponseMessage response;

                    if (model.CustomerId == 0)
                    {
                        model.CreatedBy = CurrentUserId;
                        var json = JsonConvert.SerializeObject(model);
                        var content = new StringContent(json, Encoding.UTF8, "application/json");
                        response = await client.PostAsync(apiUrl + "API/CustomerData/AddCustomer", content);
                    }
                    else
                    {
                        model.ModifiedBy = CurrentUserId;
                        var json = JsonConvert.SerializeObject(model);
                        var content = new StringContent(json, Encoding.UTF8, "application/json");
                        response = await client.PutAsync(apiUrl + "API/CustomerData/UpdateCustomer", content);
                    }

                    if (response.IsSuccessStatusCode)
                    {
                        var result = await response.Content.ReadAsStringAsync();

                        return Json(new
                        {
                            success = true,
                            message = "Customer Saved Successfully."
                        });
                    }
                    else
                    {
                        return Json(new
                        {
                            success = false,
                            message = "API Error."
                        });
                    }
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
        [PermissionAuthorize("Customer", PermissionType.Delete)]
        public async Task<JsonResult> Delete(int id)
        {
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    HttpResponseMessage response = await client.DeleteAsync(apiUrl + "API/CustomerData/DeleteCustomer?id=" + id + "&companyId=" + CurrentCompanyId +
                        "&userId=" + CurrentUserId);

                    if (response.IsSuccessStatusCode)
                    {
                        return Json(new
                        {
                            success = true,
                            message = "Customer Deleted Successfully."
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
        [PermissionAuthorize("Customer", PermissionType.View)]
        public async Task<JsonResult> GetById(int id)
        {
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    HttpResponseMessage response = await client.GetAsync(apiUrl + "API/CustomerData/GetCustomerById?id=" + id + "&companyId=" + CurrentCompanyId +
                        "&userId=" + CurrentUserId);

                    if (response.IsSuccessStatusCode)
                    {
                        var data = await response.Content.ReadAsStringAsync();
                        var customer = JsonConvert.DeserializeObject<Customer>(data);

                        return Json(new
                        {
                            success = true,
                            data = customer
                        }, JsonRequestBehavior.AllowGet);
                    }

                    return Json(new
                    {
                        success = false,
                        message = "Customer not found."
                    }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = ex.Message
                }, JsonRequestBehavior.AllowGet);
            }
        }


    }
}
