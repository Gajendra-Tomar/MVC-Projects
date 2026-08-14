using InventoryManagementSystem.DAL;
using InventoryManagementSystem.Models;
using System;
using System.Linq;
using System.Web.Mvc;

namespace InventoryManagementSystem.Controllers
{
    [Authorize]
    public class RoleController : BaseController
    {
        InventoryDBContext db = new InventoryDBContext();

        public ActionResult Index()
        {
            var data = db.Roles.Where(x => x.CompanyId == CurrentCompanyId && x.IsActive).OrderBy(x => x.RoleName).ToList();

            return View(data);
        }

        public ActionResult Add()
        {
            return View(new Role());
        }

        [HttpPost]
        public ActionResult Add(Role model)
        {
            if (ModelState.IsValid)
            {
                bool exists = db.Roles.Any(x => x.CompanyId == CurrentCompanyId && x.RoleName == model.RoleName);

                if (exists)
                {
                    ViewBag.Error = "Role already exists.";
                    return View(model);
                }

                //model.RoleId = Guid.NewGuid();

                model.CreatedDate = DateTime.Now;
                model.CreatedBy = CurrentUserId;
                model.CompanyId = CurrentCompanyId;
                model.IsActive = true;

                db.Roles.Add(model);

                db.SaveChanges();

                return RedirectToAction("Index");
            }

            return View(model);
        }

        public ActionResult Edit(int id)
        {
            var role = db.Roles.FirstOrDefault(x => x.CompanyId == CurrentCompanyId && x.RoleId == id);

            if (role == null)
            {
                return HttpNotFound();
            }

            return View(role);
        }


        [HttpPost]
        public ActionResult Edit(Role model)
        {
            if (ModelState.IsValid)
            {
                var role = db.Roles.FirstOrDefault(x => x.CompanyId == CurrentCompanyId && x.RoleId == model.RoleId);

                if (role == null)
                {
                    return HttpNotFound();
                }

                bool exists = db.Roles.Any(x => x.CompanyId == CurrentCompanyId &&
                    x.RoleName == model.RoleName &&
                    x.RoleId != model.RoleId);

                if (exists)
                {
                    ViewBag.Error = "Role already exists.";
                    return View(model);
                }

                role.RoleName = model.RoleName;
                role.Description = model.Description;
                role.ModifiedBy = CurrentUserId;
                role.ModifiedDate = DateTime.Now;
                role.IsActive = model.IsActive;

                db.SaveChanges();

                TempData["Success"] = "Role Updated Successfully.";

                return RedirectToAction("Index");
            }

            return View(model);
        }


        [HttpPost]
        public JsonResult Delete(int id)
        {
            var role = db.Roles.FirstOrDefault(x => x.CompanyId == CurrentCompanyId && x.RoleId == id && x.IsActive);

            if (role == null)
            {
                return Json(new
                {
                    success = false,
                    message = "Role Not Found"
                });
            }

            role.IsActive = false;

            db.SaveChanges();

            return Json(new
            {
                success = true,
                message = "Role Disabled Successfully."
            });
        }


        [HttpGet]
        public JsonResult GetRoles()
        {
            var roles = db.Roles
                          .Where(x => x.CompanyId == CurrentCompanyId && x.IsActive)
                          .Select(x => new
                          {
                              x.RoleId,
                              x.RoleName
                          }).ToList();

            return Json(roles, JsonRequestBehavior.AllowGet);
        }


    }
}