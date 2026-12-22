using InventoryManagementSystem.DAL;
using InventoryManagementSystem.Helpers;
using InventoryManagementSystem.Models;
using InventoryManagementSystem.Models.ViewModels;
using System;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;

namespace InventoryManagementSystem.Controllers
{
    public class AccountController : Controller
    {
        private readonly InventoryDBContext db = new InventoryDBContext();


        // =========================================================
        // LOGIN
        // =========================================================

        [HttpGet]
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
                    ViewBag.Error = "Invalid Username or Password.";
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
                    ViewBag.Error = "Invalid Username or Password.";
                    return View(model);
                }

                // Authentication Cookie
                FormsAuthentication.SetAuthCookie(user.UserName, false);

                var ticket = new FormsAuthenticationTicket(1, user.UserName, DateTime.Now, DateTime.Now.AddHours(8), false, user.UserId.ToString());

                string encryptedTicket = FormsAuthentication.Encrypt(ticket);

                HttpCookie authCookie = new HttpCookie(FormsAuthentication.FormsCookieName, encryptedTicket);

                authCookie.HttpOnly = true;

                Response.Cookies.Add(authCookie);

                // Last Login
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

                // Session
                Session["CompanyId"] = user.CompanyId;

                Session["UserId"] = user.UserId;

                Session["UserName"] = user.UserName;

                Session["CompanyRoleID"] = user.CompanyRoleId;

                Session["FullName"] = user.FullName;

                var company = db.Companies.FirstOrDefault(x => x.CompanyId == user.CompanyId);

                if (company != null)
                {
                    Session["CompanyName"] = company.CompanyName;
                }

                return RedirectToAction("Index", "Dashboard");
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;

                return View(model);
            }
        }


        // =========================================================
        // REGISTER - GET
        // =========================================================

        [HttpGet]
        public ActionResult Register()
        {
            return View();
        }


        // =========================================================
        // REGISTER - POST
        // =========================================================

        [HttpPost]
        public ActionResult Register(UserAddVM model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var error = ModelState.Values.SelectMany(x => x.Errors).Select(x => x.ErrorMessage).FirstOrDefault();

                    return Json(new
                    {
                        success = false,
                        message = error ?? "Please fill all required fields."
                    });
                }

                // Password Validation
                if (!PasswordHelper.IsValidPassword(model.Password))
                {
                    return Json(new
                    {
                        success = false,
                        message = PasswordHelper.GetPasswordValidationMessage()
                    });
                }

                // Confirm Password
                if (model.Password != model.ConfirmPassword)
                {
                    return Json(new
                    {
                        success = false,
                        message = "Password and Confirm Password do not match."
                    });
                }

                // Username
                if (db.Users.Any(x => x.CompanyId == model.CompanyId && x.UserName == model.UserName))
                {
                    return Json(new
                    {
                        success = false,
                        message = "Username already exists."
                    });
                }

                // Email
                if (db.Users.Any(x => x.CompanyId == model.CompanyId && x.Email == model.Email))
                {
                    return Json(new
                    {
                        success = false,
                        message = "Email already registered."
                    });
                }

                // Mobile
                if (db.Users.Any(x => x.CompanyId == model.CompanyId && x.MobileNo == model.MobileNo))
                {
                    return Json(new
                    {
                        success = false,
                        message = "Mobile Number already registered."
                    });
                }

                // -------------------------------------------------
                // Company Role Mapping Validation
                // -------------------------------------------------

                var roleMapping = db.CompanyRolesMappings.FirstOrDefault(x => x.CompanyRoleId == model.CompanyRoleId && x.CompanyId == model.CompanyId && x.IsActive);

                if (roleMapping == null)
                {
                    return Json(new
                    {
                        success = false,
                        message = "Invalid Company Role selected."
                    });
                }

                // Original Password
                string originalPassword = model.Password;

                // UserId
                //model.UserId = Guid.NewGuid();

                User users = new User();
                // Hash Password
                users.UserName = model.UserName;
                users.FullName = model.FullName;
                users.Email = model.Email;
                users.MobileNo = model.MobileNo;
                users.CompanyRoleId = model.CompanyRoleId;
                users.CompanyId = model.CompanyId;
                users.Password = PasswordHelper.HashPassword(originalPassword);

                users.CreatedDate = DateTime.Now;

                users.CreatedBy = null;

                users.LastPasswordChangedDate = DateTime.Now;

                users.IsLockedOut = false;

                users.EmailVerified = false;

                users.IsActive = false;

                db.Users.Add(users);

                db.SaveChanges();

                // -------------------------------------------------
                // Password History
                // -------------------------------------------------

                SavePasswordHistory(users.UserId, users.CompanyId, users.Password, users.UserId, originalPassword, "Registered User");

                // -------------------------------------------------
                // Generate OTP
                // -------------------------------------------------

                //string otp = GenerateOTP(users, "Register");

                // Email
                EmailHelper.SendEmail(model.Email, "Inventory System Registration",
                    "Hello " + model.FullName +
                    "<br/><br/>Welcome to Inventory Management System." +
                    "<br/><br/>Your Password is : <b>" +
                    originalPassword + "</b>" 

                    // + "<br/><br/>This OTP is valid for 10 minutes."
                );


                // Session / TempData
                Session["RegisterEmail"] = model.Email;

                Session["RegisterUserId"] = users.UserId;

                return Json(new
                {
                    success = true,
                    message = "User Registration successful, Password sent to your registered email."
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


        // =========================================================
        // SAVE PASSWORD HISTORY
        // =========================================================

        public void SavePasswordHistory(Guid userId, Guid companyId, string passwordHash, Guid? createdBy, string originalPassword, string passwordType)
        {
            PasswordHistory history = new PasswordHistory();

            history.UserId = userId;

            history.PasswordHash = passwordHash;

            history.Password = originalPassword;

            history.LastPasswordChangeDate = DateTime.Now;

            history.CompanyId = companyId;

            history.CreatedDate = DateTime.Now;

            history.CreatedBy = createdBy;

            history.PasswordType = passwordType;

            history.IsActive = true;

            db.PasswordHistorys.Add(history);

            db.SaveChanges();
        }


        // =========================================================
        // GENERATE OTP
        // =========================================================

        private string GenerateOTP(User model, string otpType)
        {
            string otp = new Random().Next(100000, 1000000).ToString();

            // Previous active OTP disable
            var oldOtps = db.OTPCodes.Where(x => x.UserId == model.UserId && x.OTPType == otpType && x.IsActive).ToList();

            foreach (var oldOtp in oldOtps)
            {
                oldOtp.IsActive = false;
            }

            OTPCode otpData = new OTPCode();

            otpData.UserId = model.UserId;

            otpData.OTP = otp;

            otpData.OTPType = otpType;

            otpData.ExpiryDate = DateTime.Now.AddMinutes(10);

            otpData.IsVerified = false;

            otpData.CompanyId =  model.CompanyId;

            otpData.CreatedDate = DateTime.Now;

            otpData.CreatedBy = model.UserId;

            otpData.IsActive = true;

            db.OTPCodes.Add(otpData);

            db.SaveChanges();

            return otp;
        }


        // =========================================================
        // VERIFY OTP
        // =========================================================

        [HttpPost]
        public ActionResult VerifyOTP(string otp)
        {
            try
            {
                string email = Session["RegisterEmail"]?.ToString();

                if (string.IsNullOrEmpty(email))
                {
                    return Json(new
                    {
                        success = false,
                        message = "Session expired."
                    });
                }

                var user = db.Users.FirstOrDefault(x => x.Email == email);

                if (user == null)
                {
                    return Json(new
                    {
                        success = false,
                        message = "User not found."
                    });
                }

                var otpData = db.OTPCodes.Where(x => x.UserId == user.UserId && x.OTP == otp && x.OTPType == "Register" && !x.IsVerified && x.IsActive)
                    .OrderByDescending(x => x.OTPId).FirstOrDefault();

                if (otpData == null)
                {
                    return Json(new
                    {
                        success = false,
                        message = "Invalid OTP."
                    });
                }

                if (otpData.ExpiryDate < DateTime.Now)
                {
                    otpData.IsActive = false;

                    db.SaveChanges();

                    return Json(new
                    {
                        success = false,
                        message = "OTP expired."
                    });
                }

                // Verify
                otpData.IsVerified = true;

                otpData.IsActive = false;

                user.IsActive = true;

                user.EmailVerified = true;

                db.SaveChanges();

                Session.Remove("RegisterEmail");

                Session.Remove("RegisterUserId");

                return Json(new
                {
                    success = true,
                    message = "OTP verified successfully. Account activated."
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


        // =========================================================
        // FORGOT PASSWORD - GET
        // =========================================================

        [HttpGet]
        public ActionResult ForgotPassword()
        {
            return View();
        }


        // =========================================================
        // FORGOT PASSWORD - POST
        // =========================================================

        [HttpPost]
        public ActionResult ForgotPassword(string email)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(email))
                {
                    return Json(new
                    {
                        success = false,
                        message = "Please enter email."
                    });
                }

                var user = db.Users.FirstOrDefault(x => x.Email == email && x.IsActive);

                if (user == null)
                {
                    return Json(new
                    {
                        success = false,
                        message = "Email not registered."
                    });
                }

                string otp = GenerateOTP(user, "ForgotPassword");

                EmailHelper.SendEmail(
                    user.Email,
                    "Password Reset OTP",
                    "Hello " + user.FullName +
                    "<br/><br/>Your password reset OTP is : <b>" +
                    otp +
                    "</b>" +
                    "<br/><br/>This OTP is valid for 10 minutes."
                );

                Session["ResetEmail"] = user.Email;

                return Json(new
                {
                    success = true,
                    message = "OTP sent successfully."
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


        // =========================================================
        // VERIFY FORGOT PASSWORD OTP
        // =========================================================

        [HttpPost]
        public ActionResult VerifyForgotPasswordOTP(string otp)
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

                var user = db.Users.FirstOrDefault(x => x.Email == email);

                if (user == null)
                {
                    return Json(new
                    {
                        success = false,
                        message = "User not found."
                    });
                }

                var otpData = db.OTPCodes.Where(x => x.UserId == user.UserId && x.OTP == otp && x.OTPType == "ForgotPassword" && !x.IsVerified && x.IsActive)
                    .OrderByDescending(x => x.OTPId).FirstOrDefault();

                if (otpData == null)
                {
                    return Json(new
                    {
                        success = false,
                        message = "Invalid OTP."
                    });
                }

                if (otpData.ExpiryDate < DateTime.Now)
                {
                    otpData.IsActive = false;

                    db.SaveChanges();

                    return Json(new
                    {
                        success = false,
                        message = "OTP expired."
                    });
                }

                otpData.IsVerified = true;

                otpData.IsActive = false;

                db.SaveChanges();

                Session["ResetUserId"] = user.UserId;

                return Json(new
                {
                    success = true,
                    message = "OTP verified successfully."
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


        // =========================================================
        // RESET PASSWORD - GET
        // =========================================================

        [HttpGet]
        public ActionResult ResetPassword()
        {
            return View();
        }


        // =========================================================
        // RESET PASSWORD - POST
        // =========================================================

        [HttpPost]
        public ActionResult ResetPassword(string password, string confirmPassword)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(password))
                {
                    return Json(new
                    {
                        success = false,
                        message = "Password is required."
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


                if (!PasswordHelper.IsValidPassword(password))
                {
                    return Json(new
                    {
                        success = false,
                        message = PasswordHelper.GetPasswordValidationMessage()
                    });
                }

                Guid userId;

                if (Session["ResetUserId"] == null)
                {
                    return Json(new
                    {
                        success = false,
                        message = "Session expired."
                    });
                }

                userId = (Guid)Session["ResetUserId"];

                var user = db.Users.FirstOrDefault(x => x.UserId == userId && x.IsActive);

                if (user == null)
                {
                    return Json(new
                    {
                        success = false,
                        message = "User not found."
                    });
                }
                string originalPassword = password;
                // Hash
                string hash = PasswordHelper.HashPassword(password);

                user.Password = hash;

                user.LastPasswordChangedDate = DateTime.Now;

                db.SaveChanges();

                // Password History
                SavePasswordHistory(user.UserId, user.CompanyId, hash, user.UserId, originalPassword, "Reset Password");

                Session.Remove("ResetEmail");

                Session.Remove("ResetUserId");

                return Json(new
                {
                    success = true,
                    message = "Password reset successfully."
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


        // =========================================================
        // LOGOUT
        // =========================================================

        [HttpGet]
        public ActionResult Logout()
        {
            FormsAuthentication.SignOut();

            Session.Clear();

            Session.Abandon();

            return RedirectToAction("Login");
        }
    }
}