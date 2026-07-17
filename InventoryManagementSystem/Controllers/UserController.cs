using InventoryManagementSystem.DAL;
using InventoryManagementSystem.Models;
using Newtonsoft.Json;
using System;
using System.Configuration;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace InventoryManagementSystem.Controllers
{
    [RoutePrefix("User")]
    [SessionAuthorize]
    public class UserController : Controller
    {
        private readonly string apiUrl = ConfigurationManager.AppSettings["InventoryWebAPI"];
        InventoryDBContext db = new InventoryDBContext();

        [Route("")]
        public ActionResult Index()
        {
            var data = db.Users.ToList();

            return View(data);
        }



        [HttpPost]
        public async Task<JsonResult> SaveUser(User model)
        {
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    var json = JsonConvert.SerializeObject(model);
                    var content = new StringContent(json, Encoding.UTF8, "application/json");

                    HttpResponseMessage response;

                    if (model.UserId == null)
                    {
                        response = await client.PostAsync(apiUrl + "API/UserData/AddUser", content);
                    }
                    else
                    {
                        response = await client.PutAsync(apiUrl + "API/UserData/UpdateUser", content);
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



        public async Task<JsonResult> Edit(Guid id)
        {

            try
            {
                var user = db.Users.Find(id);

                return Json(new
                {
                    success = true,
                    data = user
                }, JsonRequestBehavior.AllowGet);
            }
            catch(Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = ex.Message
                }, JsonRequestBehavior.AllowGet);
            }

        }

        [HttpPost]
        public ActionResult Edit(User model)
        {
            var user = db.Users.Find(model.UserId);

            user.UserName = model.UserName;
            user.FullName = model.FullName;
            user.RoleName = model.RoleName;
            user.IsActive = model.IsActive;

            db.SaveChanges();

            return RedirectToAction("Index");

        }


        public ActionResult Delete(int id)
        {
            var user = db.Users.Find(id);

            user.IsActive = false;

            db.SaveChanges();

            return Json(new { success = true });

        }


    }
}

