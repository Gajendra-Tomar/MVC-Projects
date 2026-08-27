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
using InventoryManagementSystem.Filters;

namespace InventoryManagementSystem.Controllers
{
    [RoutePrefix("User")]
    [SessionAuthorize]
    [PermissionAuthorize]
    public class UserController : BaseController
    {
        private readonly string apiUrl = ConfigurationManager.AppSettings["InventoryWebAPI"];
        InventoryDBContext db = new InventoryDBContext();

        [Route("")]
        public ActionResult Index()
        {
            //var ticket = FormsAuthentication.Decrypt(HttpContext.Request.Cookies[FormsAuthentication.FormsCookieName].Value);

            //string userId = Convert.ToString(ticket.UserData);

            //if (HttpContext.User.Identity.Name == null)
            //{
            //    return RedirectToAction("Login", "Account");
            //}

            var data = db.Users.Where(x => x.CompanyId == CurrentCompanyId).Include("CompanyRole").OrderByDescending(x => x.CreatedDate).ToList();

            return View(data);
        }



        [HttpPost]
        public async Task<JsonResult> SaveUser(User model)
        {
            try
            {
                var roleExists = db.CompanyRolesMappings.Any(x => x.CompanyRoleId == model.CompanyRoleId && x.CompanyId == CurrentCompanyId && x.IsActive);

                if (!roleExists)
                {
                    return Json(new
                    {
                        success = false,
                        message = "Invalid role selected."
                    });
                }

                using (HttpClient client = new HttpClient())
                {
                    model.CompanyId = CurrentCompanyId;
                    
                    HttpResponseMessage response;
                    client.BaseAddress = new Uri(apiUrl);
                    if (model.UserId == Guid.Empty)
                    {
                        model.CreatedBy = CurrentUserId;
                        var json = JsonConvert.SerializeObject(model);
                        var content = new StringContent(json, Encoding.UTF8, "application/json");
                        response = await client.PostAsync("API/UserData/AddUser", content);
                    }
                    else
                    {
                        model.ModifiedBy = CurrentUserId;
                        var json = JsonConvert.SerializeObject(model);
                        var content = new StringContent(json, Encoding.UTF8, "application/json");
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
                var user = db.Users.Include("CompanyRole").FirstOrDefault(x => x.CompanyId == CurrentCompanyId && x.UserId == id);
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

        [HttpPost]
        public JsonResult Delete(Guid id)
        {
            var user = db.Users.FirstOrDefault(x => x.CompanyId == CurrentCompanyId && x.UserId == id && x.IsActive);

            if (user == null)
            {
                return Json(new
                {
                    success = false,
                    message = "User Not Found"
                });
            }

            user.ModifiedBy = CurrentUserId;
            user.ModifiedDate = DateTime.Now;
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

