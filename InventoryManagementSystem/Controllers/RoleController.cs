using InventoryManagementSystem.DAL;
using InventoryManagementSystem.Filters;
using InventoryManagementSystem.Models;
using InventoryManagementSystem.Models.ViewModels;
using System;
using System.Linq;
using System.Web.Mvc;

namespace InventoryManagementSystem.Controllers
{
    [Authorize]
    public class RoleController : BaseController
    {
        private InventoryDBContext db = new InventoryDBContext();


        // =========================
        // ROLE LIST
        // =========================

        [HttpGet]
        [PermissionAuthorize("Role", PermissionType.View)]
        public ActionResult Index()
        {
            var data =
                (from crm in db.CompanyRolesMappings
                 join r in db.RolesMasters
                     on crm.RoleId equals r.RoleId
                 where crm.CompanyId == CurrentCompanyId
                       && crm.IsActive
                       && r.IsActive
                 orderby r.RoleName
                 select new RoleListVM
                 {
                     CompanyRoleId = crm.CompanyRoleId,
                     RoleId = r.RoleId,
                     RoleName = r.RoleName,
                     Description = r.Description,
                     IsSystemRole = r.IsSystemRole,
                     IsActive = r.IsActive
                 })
                .ToList();

            return View(data);
        }

        // =========================
        // ADD ROLE - GET
        // =========================
        public ActionResult Add()
        {
            return View(new RolesMaster());
        }


        // =========================
        // ADD ROLE - POST
        // =========================
        [HttpPost]
        [ValidateAntiForgeryToken]
        [PermissionAuthorize("Role", PermissionType.Add)]
        public ActionResult Add(RolesMaster model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }


            // Check role already assigned to current company
            bool exists =
                (from crm in db.CompanyRolesMappings
                 join r in db.RolesMasters
                     on crm.RoleId equals r.RoleId
                 where crm.CompanyId == CurrentCompanyId
                       && crm.IsActive
                       && r.IsActive
                       && r.RoleName == model.RoleName
                 select r).Any();


            if (exists)
            {
                ViewBag.Error = "Role already exists.";
                return View(model);
            }


            // Create Role in RolesMaster
            var role = new RolesMaster
            {
                RoleName = model.RoleName,
                Description = model.Description,
                IsSystemRole = false,
                IsActive = true,
                CreatedDate = DateTime.Now,
                CreatedBy = CurrentUserId
            };

            db.RolesMasters.Add(role);

            db.SaveChanges();


            // Map Role with Current Company
            var mapping = new CompanyRolesMapping
            {
                CompanyId = CurrentCompanyId,
                RoleId = role.RoleId,
                IsActive = true,
                CreatedDate = DateTime.Now,
                CreatedBy = CurrentUserId
            };

            db.CompanyRolesMappings.Add(mapping);

            db.SaveChanges();


            TempData["Success"] = "Role Added Successfully.";

            return RedirectToAction("Index");
        }


        // =========================
        // EDIT ROLE - GET
        // =========================
        public ActionResult Edit(int id)
        {
            var role =
                (from crm in db.CompanyRolesMappings
                 join r in db.RolesMasters
                     on crm.RoleId equals r.RoleId
                 where crm.CompanyRoleId == id
                       && crm.CompanyId == CurrentCompanyId
                       && crm.IsActive
                       && r.IsActive
                 select r)
                .FirstOrDefault();


            if (role == null)
            {
                return HttpNotFound();
            }


            // System role edit nahi karna
            if (role.IsSystemRole)
            {
                TempData["Error"] = "System role cannot be modified.";
                return RedirectToAction("Index");
            }


            return View(role);
        }


        // =========================
        // EDIT ROLE - POST
        // =========================
        [HttpPost]
        [ValidateAntiForgeryToken]
        [PermissionAuthorize("Role", PermissionType.Edit)]
        public ActionResult Edit(RolesMaster model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }


            // Find role mapping for current company
            var mapping =
                db.CompanyRolesMappings
                  .FirstOrDefault(x =>
                      x.CompanyRoleId == model.RoleId &&
                      x.CompanyId == CurrentCompanyId &&
                      x.IsActive);


            /*
             * IMPORTANT:
             *
             * Above condition depends on what ID
             * your Edit URL is passing.
             *
             * If Edit URL passes RoleId instead of CompanyRoleId,
             * use RoleId condition below.
             */


            var role =
                db.RolesMasters
                  .FirstOrDefault(x =>
                      x.RoleId == model.RoleId &&
                      x.IsActive);


            if (role == null)
            {
                return HttpNotFound();
            }


            if (role.IsSystemRole)
            {
                TempData["Error"] = "System role cannot be modified.";
                return RedirectToAction("Index");
            }


            // Check duplicate role for current company
            bool exists =
                (from crm in db.CompanyRolesMappings
                 join r in db.RolesMasters
                     on crm.RoleId equals r.RoleId
                 where crm.CompanyId == CurrentCompanyId
                       && crm.IsActive
                       && r.IsActive
                       && r.RoleName == model.RoleName
                       && r.RoleId != model.RoleId
                 select r).Any();


            if (exists)
            {
                ViewBag.Error = "Role already exists.";
                return View(model);
            }


            role.RoleName = model.RoleName;
            role.Description = model.Description;
            role.ModifiedBy = CurrentUserId;
            role.ModifiedDate = DateTime.Now;

            db.SaveChanges();


            TempData["Success"] = "Role Updated Successfully.";

            return RedirectToAction("Index");
        }


        // =========================
        // DELETE / DISABLE ROLE
        // =========================
        [HttpPost]
        [ValidateAntiForgeryToken]
        [PermissionAuthorize("Role", PermissionType.Delete)]
        public JsonResult Delete(int id)
        {
            var mapping =
                db.CompanyRolesMappings
                  .FirstOrDefault(x =>
                      x.CompanyRoleId == id &&
                      x.CompanyId == CurrentCompanyId &&
                      x.IsActive);


            if (mapping == null)
            {
                return Json(new
                {
                    success = false,
                    message = "Role Not Found."
                });
            }


            var role =
                db.RolesMasters
                  .FirstOrDefault(x =>
                      x.RoleId == mapping.RoleId &&
                      x.IsActive);


            if (role == null)
            {
                return Json(new
                {
                    success = false,
                    message = "Role Not Found."
                });
            }


            // System role delete nahi hoga
            if (role.IsSystemRole)
            {
                return Json(new
                {
                    success = false,
                    message = "System role cannot be deleted."
                });
            }


            // Only remove role from current company
            mapping.IsActive = false;
            mapping.ModifiedBy = CurrentUserId;
            mapping.ModifiedDate = DateTime.Now;

            db.SaveChanges();


            return Json(new
            {
                success = true,
                message = "Role Disabled Successfully."
            });
        }


        // =========================
        // GET ROLES
        // =========================
        [HttpGet]
        public JsonResult GetRoles()
        {
            var roles = (
                from crm in db.CompanyRolesMappings
                join r in db.RolesMasters
                    on crm.RoleId equals r.RoleId
                where crm.CompanyId == CurrentCompanyId
                      && crm.IsActive
                      && r.IsActive
                select new
                {
                    CompanyRoleId = crm.CompanyRoleId,
                    RoleId = r.RoleId,
                    RoleName = r.RoleName
                }
            ).OrderBy(x => x.RoleName).ToList();

            return Json(
                roles,
                JsonRequestBehavior.AllowGet
            );
        }


        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }

            base.Dispose(disposing);
        }
    }
}