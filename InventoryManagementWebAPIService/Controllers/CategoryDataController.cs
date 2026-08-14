using InventoryManagementWebAPIService.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using InventoryManagementWebAPIService.Models;

namespace InventoryManagementWebAPIService.Controllers
{
    [RoutePrefix("API/CategoryData")]
    public class CategoryDataController : ApiController
    {
        InventoryDBContext db = new InventoryDBContext();

        //[Route("CategoryList")]
        //[HttpGet]
        //public List<Category> CategoryList()
        //{
        //    var data = db.Categories.ToList();

        //    return data;
        //}

        [Route("CategoryList")]
        [HttpGet]
        public IHttpActionResult CategoryList(Guid companyId)
        {
            var data = db.Categories
                         .Where(x =>
                             x.CompanyId == companyId &&
                             x.IsActive)
                         .Select(x => new
                         {
                             x.CategoryId,
                             x.CategoryName,
                             x.Description
                         })
                         .ToList();

            return Ok(data);
        }

        //public bool SaveORUpdateCategory(Category model)
        //{
        //    try
        //    {
        //        if (model.CategoryId == 0)
        //        {
        //            model.CreatedDate = DateTime.Now;

        //            model.IsActive = true;

        //            db.Categories.Add(model);
        //        }
        //        else
        //        {
        //            var data = db.Categories.Find(model.CategoryId);

        //            data.CategoryName = model.CategoryName;

        //            data.Description = model.Description;
        //        }

        //        db.SaveChanges();

        //        return true;
        //    }
        //    catch (Exception ex)
        //    {
        //        return false;
        //    }
        //}


        [Route("SaveORUpdateCategory")]
        [HttpPost]
        public IHttpActionResult SaveORUpdateCategory(Category model)
        {
            if (model == null)
            {
                return BadRequest("Invalid category.");
            }

            if (string.IsNullOrWhiteSpace(model.CategoryName))
            {
                return BadRequest("Category Name is required.");
            }

            if (model.CategoryId == 0)
            {
                bool exists = db.Categories.Any(x =>
                    x.CompanyId == model.CompanyId &&
                    x.CategoryName == model.CategoryName &&
                    x.IsActive);

                if (exists)
                {
                    return Ok(new
                    {
                        success = false,
                        message = "Category already exists."
                    });
                }

                model.CreatedDate = DateTime.Now;
                model.IsActive = true;

                db.Categories.Add(model);
            }
            else
            {
                var data = db.Categories.FirstOrDefault(x =>
                    x.CategoryId == model.CategoryId &&
                    x.CompanyId == model.CompanyId);

                if (data == null)
                {
                    return NotFound();
                }

                bool exists = db.Categories.Any(x =>
                    x.CategoryId != model.CategoryId &&
                    x.CompanyId == model.CompanyId &&
                    x.CategoryName == model.CategoryName &&
                    x.IsActive);

                if (exists)
                {
                    return Ok(new
                    {
                        success = false,
                        message = "Category already exists."
                    });
                }

                data.CategoryName = model.CategoryName;
                data.Description = model.Description;

                data.ModifiedBy = model.ModifiedBy;
                data.ModifiedDate = DateTime.Now;
            }

            db.SaveChanges();

            return Ok(new
            {
                success = true,
                message = model.CategoryId == 0
                    ? "Category saved successfully."
                    : "Category updated successfully."
            });
        }


        //public bool DeleteCategory(int id)
        //{
        //    try
        //    {
        //        var data = db.Categories.Find(id);

        //        db.Categories.Remove(data);

        //        db.SaveChanges();

        //        return true;
        //    }
        //    catch (Exception ex)
        //    {
        //        return false;
        //    }

        //}


        [Route("DeleteCategory")]
        [HttpPost]
        public IHttpActionResult DeleteCategory(int id, Guid companyId, Guid userId)
        {
            var data = db.Categories.FirstOrDefault(x =>
                x.CategoryId == id &&
                x.CompanyId == companyId &&
                x.IsActive);

            if (data == null)
            {
                return NotFound();
            }

            data.IsActive = false;

            data.ModifiedBy = userId;

            data.ModifiedDate = DateTime.Now;

            db.SaveChanges();

            return Ok(new
            {
                success = true,
                message = "Category deleted successfully."
            });
        }


    }
}

