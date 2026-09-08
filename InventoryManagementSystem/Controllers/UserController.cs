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
        [PermissionAuthorize("Users", PermissionType.View)]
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
        [PermissionAuthorize("Users", PermissionType.Add)]
        public async Task<JsonResult> SaveUser(UserAddVM model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values.SelectMany(x => x.Errors).Select(x => x.ErrorMessage).Where(x => !string.IsNullOrEmpty(x)).ToList();

                    return Json(new
                    {
                        success = false,
                        message = errors.FirstOrDefault()
                    });
                }

                // -----------------------------
                // DUPLICATE USERNAME
                // -----------------------------

                bool usernameExists = db.Users.Any(x => x.CompanyId == CurrentCompanyId && x.UserName == model.UserName);

                if (usernameExists)
                {
                    return Json(new
                    {
                        success = false,
                        message = "Username already exists."
                    });
                }

                // -----------------------------
                // DUPLICATE EMAIL
                // -----------------------------

                bool emailExists = db.Users.Any(x => x.CompanyId == CurrentCompanyId && x.Email == model.Email);

                if (emailExists)
                {
                    return Json(new
                    {
                        success = false,
                        message = "Email already registered."
                    });
                }

                // -----------------------------
                // DUPLICATE MOBILE
                // -----------------------------

                bool mobileExists = db.Users.Any(x => x.CompanyId == CurrentCompanyId && x.MobileNo == model.MobileNo);

                if (mobileExists)
                {
                    return Json(new
                    {
                        success = false,
                        message = "Mobile Number already registered."
                    });
                }

                bool roleExists = db.CompanyRolesMappings.Any(x => x.CompanyRoleId == model.CompanyRoleId && x.CompanyId == CurrentCompanyId && x.IsActive);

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
                    //UserId = Guid.NewGuid(),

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

                db.Users.Add(user);
                db.SaveChanges();

                AccountController objaccount = new AccountController();
                objaccount.SavePasswordHistory(user.UserId, user.CompanyId, user.Password, user.UserId, originalPassword, "Registered User");

                // Email
                EmailHelper.SendEmail(model.Email, "Inventory System Registration",
                    "Hello " + model.FullName +
                    "<br/><br/>Welcome to Inventory Management System." +
                    "<br/><br/>Your Password is : <b>" +
                    originalPassword + "</b>"

                    // + "<br/><br/>This OTP is valid for 10 minutes."
                );

                return Json(new
                {
                    success = true,
                    message = "User Added Successfully,  Password sent to your registered email.",
                });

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
        [PermissionAuthorize("Users", PermissionType.Edit)]
        public async Task<JsonResult> UpdateUser(UserEditVM model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values.SelectMany(x => x.Errors).Select(x => x.ErrorMessage).Where(x => !string.IsNullOrEmpty(x)).ToList();

                    return Json(new
                    {
                        success = false,
                        message = errors.FirstOrDefault()
                    });
                }

                bool roleExists = db.CompanyRolesMappings.Any(x => x.CompanyRoleId == model.CompanyRoleId && x.CompanyId == CurrentCompanyId && x.IsActive);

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
                db.SaveChanges();

                return Json(new
                {
                    success = true,
                    message = "User Updated Successfully."
                });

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


        [HttpPost]
        [PermissionAuthorize("Users", PermissionType.Delete)]
        public JsonResult Delete(Guid id)
        {
            try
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

