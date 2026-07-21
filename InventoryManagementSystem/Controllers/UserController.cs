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
using System.Data.Entity;
using System.Web.Security;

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
            var ticket = FormsAuthentication.Decrypt(HttpContext.Request.Cookies[FormsAuthentication.FormsCookieName].Value);


            string userId = Convert.ToString(ticket.UserData);

            if (HttpContext.User.Identity.Name == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var data = db.Users.Include("Role").OrderByDescending(x => x.CreatedDate).ToList();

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
                    client.BaseAddress = new Uri(apiUrl);
                    if (model.UserId == Guid.Empty)
                    {
                        response = await client.PostAsync("API/UserData/AddUser", content);
                    }
                    else
                    {
                        response = await client.PutAsync("API/UserData/UpdateUser", content);
                    }

                    if (response.IsSuccessStatusCode)
                    {
                        var result = await response.Content.ReadAsStringAsync();

                        return Json(new
                        {
                            success = true,
                            message = model.UserId == Guid.Empty
                            ? "User Created Successfully."
                            : "User Updated Successfully."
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


        public JsonResult Edit(Guid id)
        {
            try
            {
                var user = db.Users.Include("Role").FirstOrDefault(x => x.UserId == id);
                if (user == null)
                {
                    return Json(new
                    {
                        success = false,
                        message = "User not found."
                    }, JsonRequestBehavior.AllowGet);
                }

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

        //[HttpPost]
        //public ActionResult Edit(User model)
        //{
        //    var user = db.Users.Find(model.UserId);

        //    user.UserName = model.UserName;
        //    user.FullName = model.FullName;
        //    user.RoleId = model.RoleId;
        //    user.IsActive = model.IsActive;

        //    db.SaveChanges();

        //    return RedirectToAction("Index");

        //}


        public JsonResult Delete(Guid id)
        {
            var user = db.Users.Find(id);

            if (user == null)
            {
                return Json(new
                {
                    success = false,
                    message = "User Not Found"
                });
            }

            user.IsActive = false;

            db.SaveChanges();

            return Json(new
            {
                success = true,
                message = "User Deleted Successfully."
            });

        }


    }
}

