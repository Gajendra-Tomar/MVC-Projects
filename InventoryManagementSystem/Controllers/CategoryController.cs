using DocumentFormat.OpenXml.Office2010.ExcelAc;
using InventoryManagementSystem.DAL;
using InventoryManagementSystem.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace InventoryManagementSystem.Controllers
{
    [RoutePrefix("Category")]
    [SessionAuthorize]
    public class CategoryController : Controller
    {
        InventoryDBContext db = new InventoryDBContext();
        String ServiceURL = ConfigurationManager.AppSettings["InventoryWebAPI"];
        [Route("")]
        public ActionResult Index()
        {
            //if (Session["UserId"] == null)
            if (HttpContext.User.Identity.Name == null)
            {
                return RedirectToAction("Login", "Account");
            }

            //var data = db.Categories.ToList();

            // Use API And Bind Data By Using API
            String FullURL = ServiceURL + "API/CategoryData/CategoryList";
            WebClient client = new WebClient();
            Stream ClientData = client.OpenRead(FullURL);
            StreamReader reader = new StreamReader(ClientData);
            string result_set = reader.ReadToEnd();
            var data = Newtonsoft.Json.JsonConvert.DeserializeObject<List<Category>>(result_set);

            return View(data);
        }

        
        [HttpPost]
        public ActionResult SaveORUpdateCategory(Category model)
        {
            try
            {
                string request = JsonConvert.SerializeObject(model);
                
                String FullURL = ServiceURL + "API/CategoryData/SaveORUpdateCategory";
                using (WebClient client = new WebClient())
                {
                    client.Headers[HttpRequestHeader.ContentType] = "application/json";
                    var result = client.UploadData(FullURL, Encoding.UTF8.GetBytes(request));
                    return Json(result, JsonRequestBehavior.AllowGet);

                }

            }
            catch (Exception ex)
            {
                return Json(false, JsonRequestBehavior.AllowGet);
            }

            
        }

        [HttpPost]
        public JsonResult Delete(int id)
        {
            try
            {
 
                String FullURL = ServiceURL + "API/CategoryData/DeleteCategory?id=" + id;
                WebClient client = new WebClient();
                Stream ClientData = client.OpenRead(FullURL);
                StreamReader reader = new StreamReader(ClientData);
                string result_set = reader.ReadToEnd();
                var data = Newtonsoft.Json.JsonConvert.DeserializeObject<bool>(result_set);

                return Json(data);
            }
            catch(Exception ex)
            {
                return Json(false);
            }


        }

      
    }
}