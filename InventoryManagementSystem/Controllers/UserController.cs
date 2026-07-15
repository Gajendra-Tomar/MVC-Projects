using InventoryManagementSystem.DAL;
using InventoryManagementSystem.Models;
using System;
using System.Linq;
using System.Web.Mvc;

namespace InventoryManagementSystem.Controllers
{
    [SessionAuthorize]
    public class UserController : Controller
    {

        InventoryDBContext db = new InventoryDBContext();


        public ActionResult Index()
        {
            var data = db.Users.ToList();

            return View(data);
        }



        public ActionResult Create()
        {
            return View();
        }



        [HttpPost]
        public ActionResult Create(User model)
        {

            if (ModelState.IsValid)
            {

                model.IsActive = true;

                db.Users.Add(model);

                db.SaveChanges();


                return RedirectToAction("Index");

            }

            return View(model);

        }




        public ActionResult Edit(Guid id)
        {

            var user = db.Users.Find(id);

            return View(user);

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

