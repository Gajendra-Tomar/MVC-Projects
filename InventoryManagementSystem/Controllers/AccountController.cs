using InventoryManagementSystem.DAL;
using InventoryManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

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
                var user = db.Users.FirstOrDefault(x =>
                    x.UserName == model.UserName &&
                    x.Password == model.Password &&
                    x.IsActive);

                if (user != null)
                {
                    Session["UserId"] = user.UserId;
                    Session["UserName"] = user.UserName;
                    Session["Role"] = user.RoleName;
                    Session["FullName"] = user.FullName;


                    Session["UserId"] = "admin";
                    Session["UserName"] = "admin";
                    Session["Role"] = "admin";
                    Session["FullName"] = "admin";


                    return RedirectToAction("Index", "Dashboard");
                }

                ViewBag.Error = "Invalid Username or Password";
            }

            return View(model);
        }

        public ActionResult Logout()
        {
            Session.Clear();
            Session.Abandon();

            return RedirectToAction("Login");
        }

    }
}