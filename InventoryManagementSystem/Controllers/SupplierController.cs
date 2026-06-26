using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using InventoryManagementSystem.DAL;
using InventoryManagementSystem.Models;

namespace InventoryManagementSystem.Controllers
{
    public class SupplierController : Controller
    {
        // GET: Supplier
        InventoryDBContext db = new InventoryDBContext();

        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var supplierList = db.Suppliers
                                 .OrderByDescending(x => x.SupplierId)
                                 .ToList();

            return View(supplierList);
        }

        [HttpPost]
        public JsonResult Save(Supplier model)
        {
            if (model.SupplierId == 0)
            {
                model.CreatedDate = DateTime.Now;
                model.IsActive = true;

                db.Suppliers.Add(model);
            }
            else
            {
                var supplier = db.Suppliers.Find(model.SupplierId);

                supplier.SupplierName = model.SupplierName;
                supplier.ContactNo = model.ContactNo;
                supplier.Email = model.Email;
                supplier.Address = model.Address;
            }

            db.SaveChanges();

            return Json(new
            {
                success = true,
                message = "Supplier Saved Successfully"
            });
        }

        [HttpPost]
        public JsonResult Delete(int id)
        {
            var supplier = db.Suppliers.Find(id);

            if (supplier != null)
            {
                db.Suppliers.Remove(supplier);
                db.SaveChanges();
            }

            return Json(new
            {
                success = true,
                message = "Supplier Deleted Successfully"
            });
        }
    }
}




