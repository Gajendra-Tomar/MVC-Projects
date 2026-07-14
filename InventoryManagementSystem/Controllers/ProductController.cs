using System;
using System.Linq;
using System.Web.Mvc;
using InventoryManagementSystem.DAL;
using InventoryManagementSystem.Models;
using InventoryManagementSystem.Models.ViewModels;

namespace InventoryManagementSystem.Controllers
{
    [RoutePrefix("Product")]
    [SessionAuthorize]
    public class ProductController : Controller
    {
        InventoryDBContext db = new InventoryDBContext();

        [Route("")]
        public ActionResult Index()
        {
            if (HttpContext.User.Identity.Name == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var data = (from p in db.Products
                        join c in db.Categories
                        on p.CategoryId equals c.CategoryId
                        select new ProductVM
                        {
                            ProductId = p.ProductId,
                            ProductName = p.ProductName,
                            ProductCode = p.ProductCode,
                            PurchasePrice = p.PurchasePrice,
                            SalePrice = p.SalePrice,
                            CurrentStock = p.CurrentStock,
                            CategoryName = c.CategoryName
                        }).ToList();

            return View(data);
        }

        [HttpPost]
        public JsonResult Save(Product model)
        {
            if (model.ProductId == 0)
            {
                model.CurrentStock = 0;

                model.IsActive = true;

                model.CreatedDate = DateTime.Now;

                db.Products.Add(model);
            }

            db.SaveChanges();

            return Json(true);
        }

        public JsonResult GetCategories()
        {
            var data = db.Categories
                         .Select(x => new
                         {
                             x.CategoryId,
                             x.CategoryName
                         }).ToList();

            return Json(data,
                JsonRequestBehavior.AllowGet);

        }

    }
}


