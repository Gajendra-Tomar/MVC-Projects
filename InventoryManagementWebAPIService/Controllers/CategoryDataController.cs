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
    [RoutePrefix("api/CategoryData")]
    public class CategoryDataController : ApiController
    {
        InventoryDBContext db = new InventoryDBContext();

        [Route("CategoryList")]
        [HttpGet]
        public List<Category> CategoryList()
        {
            var data = db.Categories.ToList();

            return data;
        }

        public bool SaveORUpdateCategory(Category model)
        {
            try
            {
                if (model.CategoryId == 0)
                {
                    model.CreatedDate = DateTime.Now;

                    model.IsActive = true;

                    db.Categories.Add(model);
                }
                else
                {
                    var data = db.Categories
                                 .Find(model.CategoryId);

                    data.CategoryName =
                        model.CategoryName;

                    data.Description =
                        model.Description;
                }

                db.SaveChanges();

                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public bool DeleteCategory(int id)
        {
            try
            {
                var data = db.Categories.Find(id);

                db.Categories.Remove(data);

                db.SaveChanges();

                return true;
            }
            catch (Exception ex)
            {
                return false;
            }

        }



    }
}

