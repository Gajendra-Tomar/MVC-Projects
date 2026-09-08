using DocumentFormat.OpenXml.Office2010.ExcelAc;
using InventoryManagementSystem.DAL;
using InventoryManagementSystem.Filters;
using InventoryManagementSystem.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace InventoryManagementSystem.Controllers
{
    [RoutePrefix("Category")]
    [SessionAuthorize]
    public class CategoryController : BaseController
    {
        InventoryDBContext db = new InventoryDBContext();
        private readonly string ServiceURL = ConfigurationManager.AppSettings["InventoryWebAPI"];

        [HttpGet]
        [Route("")]
        [PermissionAuthorize("Category", PermissionType.View)]
        public async Task<ActionResult> Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            using (HttpClient client = new HttpClient())
            {
                var response = await client.GetAsync(ServiceURL + "API/CategoryData/CategoryList?companyId=" + CurrentCompanyId);
                string responsejson = JsonConvert.SerializeObject(response);
                if (!response.IsSuccessStatusCode)
                {
                    return View(new List<Category>());
                }

                var json = await response.Content.ReadAsStringAsync();

                var data = JsonConvert.DeserializeObject<List<Category>>(json);

                return View(data);
            }
        }


        [HttpPost]
        [PermissionAuthorize("Category", PermissionType.Add)]
        public async Task<JsonResult> SaveORUpdateCategory(Category model)
        {
            try
            {
                if (model == null)
                {
                    return Json(new
                    {
                        success = false,
                        message = "Invalid category data."
                    });
                }

                if (string.IsNullOrWhiteSpace(model.CategoryName))
                {
                    return Json(new
                    {
                        success = false,
                        message = "Category Name is required."
                    });
                }
                model.CreatedBy = CurrentUserId;
                model.CompanyId = CurrentCompanyId;
                var json = JsonConvert.SerializeObject(model);

                using (HttpClient client = new HttpClient())
                {
                    var content = new StringContent(json, Encoding.UTF8, "application/json");

                    var response = await client.PostAsync(ServiceURL + "API/CategoryData/SaveORUpdateCategory", content);

                    var result = await response.Content.ReadAsStringAsync();

                    if (response.IsSuccessStatusCode)
                    {
                        return Json(JsonConvert.DeserializeObject(result));
                    }

                    return Json(new
                    {
                        success = false,
                        message = result
                    });
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }
        
        [HttpPost]
        [PermissionAuthorize("Category", PermissionType.Delete)]
        public async Task<JsonResult> Delete(int id)
        {
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    string url = ServiceURL + "API/CategoryData/DeleteCategory?id=" + id + "&companyId=" + CurrentCompanyId + "&userId=" + CurrentUserId;

                    var response = await client.PostAsync(url, null);

                    var result = await response.Content.ReadAsStringAsync();

                    return Json(JsonConvert.DeserializeObject(result));
                }
            }
            catch(Exception ex)
            {
                throw;
            }
        }


    }
}