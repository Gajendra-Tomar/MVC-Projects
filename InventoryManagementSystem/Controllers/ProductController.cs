using System;
using InventoryManagementSystem.DAL;
using InventoryManagementSystem.Filters;
using InventoryManagementSystem.Helper;
using InventoryManagementSystem.Models;
using InventoryManagementSystem.Models.ViewModels;
using Newtonsoft.Json;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace InventoryManagementSystem.Controllers
{
    [RoutePrefix("Product")]
    [SessionAuthorize]
    public class ProductController : BaseController
    {
        InventoryDBContext db = new InventoryDBContext();

        [HttpGet]
        [Route("")]
        [PermissionAuthorize("Product", PermissionType.View)]
        public ActionResult Index()
        {
            if (HttpContext.User.Identity.Name == null)
            {
                return RedirectToAction("Login", "Account");
            }
            
            var data = (from p in db.Products
                        join c in db.Categories
                            on p.CategoryId equals c.CategoryId
                        where p.CompanyId == CurrentCompanyId
                              && c.CompanyId == CurrentCompanyId
                              //&& p.IsActive
                              && c.IsActive
                        select new ProductVM
                        {
                            ProductId = p.ProductId,
                            ProductName = p.ProductName,
                            ProductCode = p.ProductCode,
                            PurchasePrice = p.PurchasePrice,
                            SalePrice = p.SalePrice,
                            CurrentStock = p.CurrentStock,
                            CategoryName = c.CategoryName,
                            CategoryId = c.CategoryId,
                            IsActive = p.IsActive
                        }).ToList();

            return View(data);
        }

        [HttpPost]
        [PermissionAuthorize("Product", PermissionType.Add)]
        public JsonResult Save(Product model)
        {
            bool exists = db.Products.Any(x => x.CompanyId == CurrentCompanyId && x.ProductName == model.ProductName && x.ProductId != model.ProductId && x.IsActive);

            if (exists)
            {
                return Json(new
                {
                    success = false,
                    message = "Product already exists."
                });
            }

            if (model.ProductId == 0)
            {
                model.CompanyId = CurrentCompanyId;

                model.CreatedBy = CurrentUserId;

                model.CreatedDate = DateTime.Now;

                model.CurrentStock = 0;

                model.IsActive = model.IsActive;

                db.Products.Add(model);
                db.SaveChanges();

                AuditHelper.SaveLog(db, CurrentCompanyId, CurrentUserId, CurrentUserName, "Product", "Add", model.ProductId.ToString(), null,
                JsonConvert.SerializeObject(model), Request);
            }
            else
            {
                var product = db.Products.FirstOrDefault(x => x.CompanyId == CurrentCompanyId && x.ProductId == model.ProductId);

                if (product == null)
                {
                    return Json(false);
                }

                product.ProductName = model.ProductName;

                product.ProductCode = model.ProductCode;

                product.CategoryId = model.CategoryId;

                product.PurchasePrice = model.PurchasePrice;

                product.SalePrice = model.SalePrice;

                product.ModifiedBy = CurrentUserId;

                product.ModifiedDate = DateTime.Now;
                product.IsActive = model.IsActive;
                db.SaveChanges();

                //var oldData = JsonConvert.SerializeObject(product);

                // update fields

                // AuditHelper.SaveLog(db, CurrentCompanyId, CurrentUserId, CurrentUserName, "Product", "Update", product.ProductId.ToString(), oldData,
                // JsonConvert.SerializeObject(product), Request);

            }
           
            return Json(true);
        }

        public JsonResult GetCategories()
        {
            Guid companyId = CurrentCompanyId;

            var data = db.Categories.Where(x => x.CompanyId == companyId && x.IsActive)
                         .Select(x => new
                         {
                             x.CategoryId,
                             x.CategoryName
                         }).ToList();

            return Json(data, JsonRequestBehavior.AllowGet);

        }


        [HttpPost]
        [PermissionAuthorize("Product", PermissionType.Delete)]
        public async Task<JsonResult> Delete(int id)
        {
            try
            {
                string result = string.Empty;
                var product = db.Products.FirstOrDefault(x => x.CompanyId == CurrentCompanyId && x.ProductId == id && x.IsActive);

                if(product != null)
                {
                    product.IsActive = false;
                    product.ModifiedBy = CurrentUserId;
                    product.ModifiedDate = DateTime.Now;
                    db.SaveChanges();
                }
                result = "Category deleted successfully.";                
                return Json(JsonConvert.DeserializeObject(result));
            }
            catch (Exception ex)
            {
                throw;
            }
        }


    }
}


