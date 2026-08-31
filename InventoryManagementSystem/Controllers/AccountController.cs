using InventoryManagementSystem.DAL;
using InventoryManagementSystem.Helpers;
using InventoryManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;

namespace InventoryManagementSystem.Controllers
{
    public class AccountController : Controller // BaseController
    {
        InventoryDBContext db = new InventoryDBContext();
        // GET: Account
        public ActionResult Index()
        {
            return View();
        }


        public ActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                var user = db.Users.FirstOrDefault(x => x.UserName == model.UserName && x.IsActive);

                if (user == null)
                {
                    ViewBag.Error = "Invalid Username or Password";
                    return View(model);
                }

                if (user.IsLockedOut)
                {
                    ViewBag.Error = "Your account has been locked.";
                    return View(model);
                }

                bool passwordValid = PasswordHelper.VerifyPassword(model.Password, user.Password);

                if (!passwordValid)
                {
                    ViewBag.Error = "Invalid Username or Password";
                    return View(model);
                }

                FormsAuthentication.SetAuthCookie(user.UserName, false);

                var ticket = new FormsAuthenticationTicket(1, user.UserName, DateTime.Now, DateTime.Now.AddHours(8), false, user.UserId.ToString());

                string encryptedTicket = FormsAuthentication.Encrypt(ticket);

                HttpCookie authCookie = new HttpCookie(FormsAuthentication.FormsCookieName, encryptedTicket);

                authCookie.HttpOnly = true;

                Response.Cookies.Add(authCookie);

                user.LastLoginDate = DateTime.Now;

                try
                {
                    db.SaveChanges();
                }
                catch (System.Data.Entity.Validation.DbEntityValidationException ex)
                {
                    foreach (var entityError in ex.EntityValidationErrors)
                    {
                        foreach (var validationError in entityError.ValidationErrors)
                        {
                            System.Diagnostics.Debug.WriteLine(
                                "Property: " +
                                validationError.PropertyName +
                                " | Error: " +
                                validationError.ErrorMessage
                            );
                        }
                    }

                    throw;
                }

                Session["CompanyId"] = user.CompanyId;
                Session["CompanyName"] = user.Company.CompanyName;

                Session["UserId"] = user.UserId;
                Session["UserName"] = user.UserName;
                Session["CompanyRoleID"] = user.CompanyRoleId;
                Session["FullName"] = user.FullName;

                return RedirectToAction(
                    "Index",
                    "Dashboard"
                );
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View(model);
            }
        }


        public ActionResult Register()
        {
            return View();
        }


        [HttpPost]
        public ActionResult Register(User model)
        {
            string result = string.Empty;
            try
            {
                if (ModelState.IsValid)
                {

                    var existUser = db.Users.FirstOrDefault(x => x.Email == model.Email || x.MobileNo == model.MobileNo);

                    if (existUser != null)
                    {
                        if (existUser.Email == model.Email)
                        {
                            ViewBag.Error = "Email already registered.";
                            result = "Email already registered.";
                        }
                        else
                        {
                            ViewBag.Error = "Mobile Number already registered.";
                            result = "Mobile Number already registered.";
                        }

                        return Json(new
                        {
                            success = false,
                            message = result
                        });
                    }

                    if (model.Password != model.ConfirmPassword)
                    {
                        ViewBag.Error = "Password and Confirm Password do not match.";
                        result = "Password and Confirm Password do not match.";
                        return Json(new
                        {
                            success = false,
                            message = result
                        });
                    }
                    if (model.Password.Length < 8)
                    {
                        ViewBag.Error = "Password must be at least 8 characters.";
                        result = "Password must be at least 8 characters.";
                        return Json(new
                        {
                            success = false,
                            message = result
                        });
                    }
                    string originalPassword = model.Password;

                    model.Password = PasswordHelper.HashPassword(model.Password);
                    model.UserId = Guid.NewGuid();
                    model.UserName = "IMS" + model.UserId.ToString("N").Substring(0, 8).ToUpper();
                    //model.RoleId = model.RoleId;  //  1; //  "User";
                    model.CompanyRoleId = model.CompanyRoleId;  //  1; //  "User";
                    model.CreatedBy = null;
                    model.LastPasswordChangedDate = DateTime.Now;
                    //model.IsLockedOut = false;
                    model.IsActive = false;
                    //model.UserName = GenerateUserName();
                    model.CreatedDate = DateTime.Now;

                    //model.CompanyId = CurrentCompanyId;
                    model.CompanyId = model.CompanyId;

                    db.Users.Add(model);

                    db.SaveChanges();

                    TempData["Email"] = model.Email;
                    TempData["MobileNo"] = model.MobileNo;
                    string OTPType = "Register";
                    string otp = GenerateOTP(model, OTPType);

                    PasswordHistory(model, originalPassword, "Registered User");

                    EmailHelper.SendEmail(model.Email,
                    "Inventory System Registration",
                    "Hello " + model.FullName +
                    "<br/>Welcome to Inventory Management System." +
                    "<br/>Your OTP is : " + otp +
                    "<br/>This OTP is valid for 10 Minutes."
                    );


                    //EmailHelper.SendEmail(model.Email,
                    //"Inventory System Registration",
                    //"Hello " + model.FullName +
                    //"<br/>Your Account Created Successfully." +
                    //"<br/>Username : " + model.UserName +
                    //"<br/>Password : " + originalPassword
                    //);

                    return Json(new
                    {
                        success = true,
                        message = "OTP sent successfully"
                    });
                    
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return Json(new
                {
                    success = false,
                    message = "Error :- "+ ex.Message
                });

            }
            return Json(new
            {
                success = false,
                message = "Please Fill All Required Valid Fields.."
            });

        }

        public string PasswordHistory(User model, string originalPassword, string passwordType)
        {
            // Below Entry in PasswordHistory Table

            try
            {
                //var existUser = db.Users.FirstOrDefault(x => x.Email == model.Email && x.CompanyId == CurrentCompanyId);
                //var existUser = db.Users.FirstOrDefault(x => x.Email == model.Email && x.CompanyId == model.CompanyId);
                var existUser = db.Users.FirstOrDefault(x => x.UserId == model.UserId && x.CompanyId == model.CompanyId);
                if (existUser != null)
                {
                    PasswordHistory pass = new PasswordHistory();

                    pass.UserId = existUser.UserId;
                    pass.PasswordHash = PasswordHelper.HashPassword(originalPassword);
                    pass.Password = originalPassword;
                    pass.LastPasswordChangeDate = DateTime.Now;
                    pass.PasswordType = passwordType;
                    //pass.CompanyId = CurrentCompanyId;
                    pass.CompanyId = model.CompanyId;
                    pass.CreatedBy = existUser.UserId;
                    pass.CreatedDate = DateTime.Now;

                    pass.IsActive = true;

                    db.PasswordHistorys.Add(pass);

                    db.SaveChanges();

                }

                // =====END==============
                return "Saved Password History Sucessfully";
            }
            catch (Exception ex)
            {
                return "error";
            }


        }

        public ActionResult ForgotPassword()
        {
            return View();
        }


        [HttpPost]
        public ActionResult ForgotPassword(string email)
        {

            try
            {
                var user = db.Users.FirstOrDefault(x => x.Email == email && x.IsActive);

                if (user == null)
                {
                    return Json(new
                    {
                        success = false,
                        message = "Email not registered"
                    });
                    //ViewBag.Error = "Email not registered";
                    //return View();
                }

                string OTPType = "ForgotPassword";
                string otp = GenerateOTP(user, OTPType);

                EmailHelper.SendEmail(email, "Password Reset OTP", "Your OTP is : " + otp);

                TempData["Email"] = email;
                Session["ResetEmail"] = email;

                return Json(new
                {
                    success = true,
                    message = "OTP sent successfully"
                });

                //return RedirectToAction("VerifyOTP");
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = "Error"
                });

            }

        }

        private string GenerateOTP(User model, string OTPType)
        {
            Random random = new Random();

            string otp = new Random().Next(100000, 999999).ToString();

            OTPCode otpData = new OTPCode();

            otpData.UserId = model.UserId;

            otpData.Email = model.Email;

            otpData.MobileNo = model.MobileNo;

            otpData.OTP = otp;

            otpData.OTPType = OTPType;

            otpData.IsVerified = false;

            otpData.ExpiryDate = DateTime.Now.AddMinutes(10);

            otpData.CreatedDate = DateTime.Now;
            otpData.CreatedBy = model.UserId;
            //otpData.CompanyId = CurrentCompanyId;
            otpData.CompanyId = model.CompanyId;

            db.OTPCodes.Add(otpData);

            db.SaveChanges();

            return otp;
        }


        [HttpPost]
        public ActionResult VerifyOTP(string otp)
        {

            try
            {
                string email = TempData["Email"].ToString();
                //string mobileNo = TempData["MobileNo"].ToString();

                var user = db.Users.FirstOrDefault(x => x.Email == email);

                if (user == null)
                {
                    return Json(new
                    {
                        success = false,
                        message = "User not found"
                    });

                    //ViewBag.Error = "User not found";
                    //return "User not found";

                }

                var otpData = db.OTPCodes.Where(x => x.UserId == user.UserId && x.OTP == otp &&
                    x.IsVerified == false && x.ExpiryDate > DateTime.Now).OrderByDescending(x => x.OTPId).FirstOrDefault();

                if (otpData == null)
                {

                    return Json(new
                    {
                        success = false,
                        message = "Invalid OTP"
                    });

                }

                if (otpData.ExpiryDate < DateTime.Now)
                {

                    return Json(new
                    {
                        success = false,
                        message = "OTP Expired"
                    });

                }


                user.IsActive = true;
                user.EmailVerified = true;

                otpData.IsVerified = true;

                otpData.IsActive = false;
                db.SaveChanges();

                //string Newpassword = PasswordHelper.GeneratePassword(12);
                
                //UserPassword pass = new UserPassword();
                //pass.UserId = user.UserId;
                //pass.PasswordHash = PasswordHelper.HashPassword(Newpassword);
                //pass.Password = Newpassword;
                //pass.PasswordChangeDate = DateTime.Now;
                //pass.IsActive = false;
                //db.UserPasswords.Add(pass);
                //db.SaveChanges();

                // ye Method Abhi Modify krna he

                TempData["ResetUserId"] = user.UserId;


                return Json(new
                {
                    success = true,
                    message = "Success"
                });


                //return "Password sucessfully reset, please check your register email.";
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = "Error"
                });


                //return "Error";
            }

        }

        public ActionResult Logout()
        {
            Session.Clear();
            Session.Abandon();

            return RedirectToAction("Login");
        }

        private string GenerateUserName()
        {
            string prefix = "IMS";

            int nextNumber = 1;

            var lastUser = db.Users.OrderByDescending(x => x.CreatedDate).FirstOrDefault();

            if (lastUser != null && !string.IsNullOrEmpty(lastUser.UserName))
            {
                string lastNumber = lastUser.UserName.Replace(prefix, "");

                int number;

                if (int.TryParse(lastNumber, out number))
                {
                    nextNumber = number + 1;
                }
            }

            return prefix + nextNumber.ToString("D6");
        }


        [HttpGet]
        public ActionResult ResetPassword()
        {
            return View();
        }

        [HttpPost]
        public JsonResult ResetPassword(String password, String confirmPassword)
        {
            try
            {
                string email = Session["ResetEmail"]?.ToString();

                if (string.IsNullOrEmpty(email))
                {
                    return Json(new
                    {
                        success = false,
                        message = "Session expired."
                    });
                }

                var user = db.Users.FirstOrDefault(x => x.Email == email && x.IsActive);

                if (user == null)
                {
                    return Json(new
                    {
                        success = false,
                        message = "User not found."
                    });
                }

                if (password != confirmPassword)
                {
                    return Json(new
                    {
                        success = false,
                        message = "Password and Confirm Password do not match."
                    });
                }

                if (password.Length < 8)
                {
                    return Json(new
                    {
                        success = false,
                        message = "Password must be at least 8 characters."
                    });
                }

                // Generate New Password
                //string newPassword = PasswordHelper.GeneratePassword(12);

                // Hash Password
                string hashPassword = PasswordHelper.HashPassword(password);

                // Update User Password
                user.Password = hashPassword;
                user.LastPasswordChangedDate = DateTime.Now;

                db.SaveChanges();

                // Password History
                PasswordHistory(user, password, "Reset Password");

                // Send Email
                EmailHelper.SendEmail(
                    user.Email,
                    "Inventory Management System - New Password",
                    "Hello " + user.FullName +
                    "<br/><br/>Your password has been reset successfully." +
                    "<br/><br/>Username : <b>" + user.UserName + "</b>" +
                    "<br/>Password : <b>" + password + "</b>"
                );

                Session.Remove("ResetEmail");

                return Json(new
                {
                    success = true,
                    message = "Your password has been reset successfully, " +
                    "<br/> and sent to your registered email."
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



    }
}