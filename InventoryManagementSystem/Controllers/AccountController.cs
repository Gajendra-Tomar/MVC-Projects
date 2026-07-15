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
    public class AccountController : Controller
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
            if (ModelState.IsValid)
            {
                string hashPassword = PasswordHelper.HashPassword(model.Password);

                var user = db.Users.FirstOrDefault(x =>
                    x.UserName == model.UserName &&
                    x.Password == hashPassword &&
                    x.IsActive);

                if (user != null)
                {

                    bool passwordValid = PasswordHelper.VerifyPassword(model.Password, user.Password);

                    if (passwordValid)
                    {
                        FormsAuthentication.SetAuthCookie(user.UserName, false);

                        var ticket = new FormsAuthenticationTicket(1, user.UserName, DateTime.Now, DateTime.Now, false, user.UserId.ToString());

                        string encryptedTicket = FormsAuthentication.Encrypt(ticket);


                        Response.Cookies.Add(new HttpCookie(FormsAuthentication.FormsCookieName, encryptedTicket));

                        Session["UserId"] = user.UserId;
                        Session["UserName"] = user.UserName;
                        Session["Role"] = user.RoleName;
                        Session["FullName"] = user.FullName;


                        return RedirectToAction(
                            "Index",
                            "Dashboard"
                        );

                    }

                }

                ViewBag.Error = "Invalid Username or Password";
            }

            return View(model);
        }

        public ActionResult Register()
        {
            return View();
        }


        [HttpPost]
        public ActionResult Register(User model)
        {

            try
            {
                if (ModelState.IsValid)
                {

                    var existUser = db.Users.FirstOrDefault(x => x.UserName == model.UserName);

                    if (existUser != null)
                    {
                        ViewBag.Error = "Username already exists";
                        return View(model);
                    }
                    string originalPassword = model.Password;

                    model.Password = PasswordHelper.HashPassword(model.Password);

                    model.RoleName = "User";

                    model.IsActive = true;

                    model.CreatedDate = DateTime.Now;


                    db.Users.Add(model);

                    db.SaveChanges();

                    PasswordHistory(model, originalPassword);

                    EmailHelper.SendEmail(model.Email,
                    "Inventory System Registration",
                    "Hello " + model.FullName +
                    "<br/>Your Account Created Successfully." +
                    "<br/>Username : " + model.UserName +
                    "<br/>Password : " + originalPassword
                    );

                    return RedirectToAction("Login");

                }
            }
            catch (Exception ex)
            {

            }


            return View(model);
        }

        public string PasswordHistory(User model, string originalPassword)
        {
            // Below Entry in PasswordHistory Table

            try
            {
                var existUser = db.Users.FirstOrDefault(x => x.UserName == model.UserName);
                if (existUser != null)
                {
                    UserPassword pass = new UserPassword();

                    pass.UserId = existUser.UserId;

                    pass.PasswordHash = PasswordHelper.HashPassword(originalPassword);
                    pass.Password = originalPassword;
                    pass.PasswordChangeDate = DateTime.Now;

                    pass.IsActive = true;

                    db.UserPasswords.Add(pass);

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

        private string GeneratePassword()
        {
            return Guid.NewGuid().ToString().Substring(0, 8);
        }

        private string GenerateOTP(User user, string OTPType)
        {
            Random random = new Random();

            string otp = new Random().Next(100000, 999999).ToString();

            OTPCode otpData = new OTPCode();

            otpData.UserId = user.UserId;

            otpData.Email = user.Email;

            otpData.MobileNo = user.MobileNo;

            otpData.OTP = otp;

            otpData.OTPType = OTPType;

            otpData.IsVerified = false;

            otpData.ExpiryTime =
            DateTime.Now.AddMinutes(10);

            otpData.CreatedDate = DateTime.Now;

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
                    x.IsVerified == false).OrderByDescending(x => x.OTPId).FirstOrDefault();

                if (otpData == null)
                {

                    return Json(new
                    {
                        success = false,
                        message = "Invalid OTP"
                    });

                }

                if (otpData.ExpiryTime < DateTime.Now)
                {

                    return Json(new
                    {
                        success = false,
                        message = "OTP Expired"
                    });

                }

                otpData.IsVerified = true;

                db.SaveChanges();

                string Newpassword = GeneratePassword();
                UserPassword pass = new UserPassword();

                pass.UserId = user.UserId;

                pass.PasswordHash = PasswordHelper.HashPassword(Newpassword);
                pass.Password = Newpassword;
                pass.PasswordChangeDate = DateTime.Now;

                pass.IsActive = false;

                db.UserPasswords.Add(pass);

                db.SaveChanges();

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

    }
}