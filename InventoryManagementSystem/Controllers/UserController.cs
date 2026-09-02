using DocumentFormat.OpenXml.Spreadsheet;
using InventoryManagementSystem.DAL;
using InventoryManagementSystem.Filters;
using InventoryManagementSystem.Helpers;
using InventoryManagementSystem.Models;
using InventoryManagementSystem.Models.ViewModels;
using Newtonsoft.Json;
using System;
using System.Configuration;
using System.Data.Entity;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;
using System.Web.Security;

namespace InventoryManagementSystem.Controllers
{
    [RoutePrefix("User")]
    [SessionAuthorize]
    //[PermissionAuthorize]
    public class UserController : BaseController
    {
        private readonly string apiUrl = ConfigurationManager.AppSettings["InventoryWebAPI"];
        InventoryDBContext db = new InventoryDBContext();

        [HttpGet]
        [Route("")]
        [PermissionAuthorize("User", PermissionType.View)]
        public ActionResult Index()
        {
            //var ticket = FormsAuthentication.Decrypt(HttpContext.Request.Cookies[FormsAuthentication.FormsCookieName].Value);

            //string userId = Convert.ToString(ticket.UserData);

            //if (HttpContext.User.Identity.Name == null)
            //{
            //    return RedirectToAction("Login", "Account");
            //}

            var data = (from u in db.Users
                    join crm in db.CompanyRolesMappings
                    on u.CompanyRoleId equals crm.CompanyRoleId
                    join r in db.RolesMasters
                    on crm.RoleId equals r.RoleId
                    where u.CompanyId == CurrentCompanyId && crm.IsActive && r.IsActive // && u.IsActive
                    select new UserListVM
                    {
                        UserId = u.UserId,

                        UserName = u.UserName,

                        FullName = u.FullName,

                        Email = u.Email,

                        MobileNo = u.MobileNo,

                        CompanyRoleId = u.CompanyRoleId,

                        RoleId = r.RoleId,

                        RoleName = r.RoleName,

                        IsLockedOut = u.IsLockedOut,

                        EmailVerified = u.EmailVerified,

                        IsActive = u.IsActive,

                        LastLoginDate = u.LastLoginDate,

                        CreatedDate = u.CreatedDate
                    }).OrderByDescending(x => x.CreatedDate).ToList();

            return View(data);
        }

        //[AllowAnonymous]
        [HttpPost]
        [PermissionAuthorize("User", PermissionType.Add)]
        public async Task<JsonResult> SaveUser(UserAddVM model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values
                        .SelectMany(x => x.Errors)
                        .Select(x => x.ErrorMessage)
                        .Where(x => !string.IsNullOrEmpty(x))
                        .ToList();

                    return Json(new
                    {
                        success = false,
                        message = errors.FirstOrDefault()
                    });
                }

                bool roleExists = db.CompanyRolesMappings.Any(x =>
                    x.CompanyRoleId == model.CompanyRoleId &&
                    x.CompanyId == CurrentCompanyId &&
                    x.IsActive);

                if (!roleExists)
                {
                    return Json(new
                    {
                        success = false,
                        message = "Invalid role selected."
                    });
                }
                string originalPassword = model.Password;
                var user = new User
                {
                    UserId = Guid.NewGuid(),

                    UserName = model.UserName.Trim(),

                    // IMPORTANT:
                    // Yahan password ko hash/encrypt karna chahiye.
                    Password = PasswordHelper.HashPassword(model.Password),

                    FullName = model.FullName.Trim(),

                    CompanyRoleId = model.CompanyRoleId,

                    Email = model.Email.Trim(),

                    MobileNo = model.MobileNo.Trim(),

                    CompanyId = CurrentCompanyId,

                    CreatedBy = CurrentUserId,

                    CreatedDate = DateTime.Now,

                    IsActive = model.IsActive,

                    IsLockedOut = false,

                    EmailVerified = false
                };

                using (HttpClient client = new HttpClient())
                {
                    client.BaseAddress = new Uri(apiUrl);

                    var json = JsonConvert.SerializeObject(user);

                    var content = new StringContent(json, Encoding.UTF8, "application/json");

                    HttpResponseMessage response = await client.PostAsync("API/UserData/AddUser", content);

                    if (response.IsSuccessStatusCode)
                    {
                        AccountController objaccount = new AccountController();
                        objaccount.SavePasswordHistory(user.UserId, user.CompanyId, user.Password, user.UserId, originalPassword, "Registered User");
                        return Json(new
                        {
                            success = true,
                            message = "User Created Successfully."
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

        [HttpPost]
        [PermissionAuthorize("User", PermissionType.Edit)]
        public async Task<JsonResult> UpdateUser(UserEditVM model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values
                        .SelectMany(x => x.Errors)
                        .Select(x => x.ErrorMessage)
                        .Where(x => !string.IsNullOrEmpty(x))
                        .ToList();

                    return Json(new
                    {
                        success = false,
                        message = errors.FirstOrDefault()
                    });
                }

                bool roleExists = db.CompanyRolesMappings.Any(x =>
                    x.CompanyRoleId == model.CompanyRoleId &&
                    x.CompanyId == CurrentCompanyId &&
                    x.IsActive);

                if (!roleExists)
                {
                    return Json(new
                    {
                        success = false,
                        message = "Invalid role selected."
                    });
                }

                var user = db.Users.FirstOrDefault(x => x.UserId == model.UserId && x.CompanyId == CurrentCompanyId);

                if (user == null)
                {
                    return Json(new
                    {
                        success = false,
                        message = "User not found."
                    });
                }

                user.UserName = model.UserName.Trim();
                user.FullName = model.FullName.Trim();
                user.CompanyRoleId = model.CompanyRoleId;
                user.Email = model.Email.Trim();
                user.MobileNo = model.MobileNo.Trim();
                user.IsActive = model.IsActive;

                user.ModifiedBy = CurrentUserId;
                user.ModifiedDate = DateTime.Now;

                using (HttpClient client = new HttpClient())
                {
                    client.BaseAddress = new Uri(apiUrl);

                    var json = JsonConvert.SerializeObject(user);

                    var content = new StringContent(json, Encoding.UTF8, "application/json");

                    var response = await client.PutAsync("API/UserData/UpdateUser", content);

                    if (response.IsSuccessStatusCode)
                    {
                        return Json(new
                        {
                            success = true,
                            message = "User Updated Successfully."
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


        //public JsonResult Edit(Guid id)
        //{
        //    try
        //    {
        //        var user = db.Users.Include("CompanyRole").FirstOrDefault(x => x.CompanyId == CurrentCompanyId && x.UserId == id);
        //        if (user == null)
        //        {
        //            return Json(new
        //            {
        //                success = false,
        //                message = "User not found."
        //            }, JsonRequestBehavior.AllowGet);
        //        }

        //        return Json(new
        //        {
        //            success = true,
        //            data = user
        //        }, JsonRequestBehavior.AllowGet);
        //    }
        //    catch(Exception ex)
        //    {
        //        return Json(new
        //        {
        //            success = false,
        //            message = ex.Message
        //        }, JsonRequestBehavior.AllowGet);
        //    }

        //}

        [HttpGet]
        public JsonResult Edit(Guid id)
        {
            try
            {
                var data = (
                    from u in db.Users
                    join crm in db.CompanyRolesMappings
                        on u.CompanyRoleId equals crm.CompanyRoleId
                    join r in db.RolesMasters
                        on crm.RoleId equals r.RoleId
                    where u.UserId == id
                          && u.CompanyId == CurrentCompanyId
                          && u.IsActive
                          && crm.IsActive
                          && r.IsActive
                    select new
                    {
                        UserId = u.UserId,
                        UserName = u.UserName,
                        FullName = u.FullName,
                        Email = u.Email,
                        MobileNo = u.MobileNo,

                        CompanyRoleId = u.CompanyRoleId,

                        RoleId = r.RoleId,
                        RoleName = r.RoleName,

                        IsLockedOut = u.IsLockedOut,
                        EmailVerified = u.EmailVerified,
                        IsActive = u.IsActive,

                        LastLoginDate = u.LastLoginDate,
                        LastPasswordChangedDate = u.LastPasswordChangedDate
                    }
                ).FirstOrDefault();

                if (data == null)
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
                    data = data
                }, JsonRequestBehavior.AllowGet);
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
        [PermissionAuthorize("User", PermissionType.Delete)]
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

