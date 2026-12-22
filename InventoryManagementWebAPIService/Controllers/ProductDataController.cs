using InventoryManagementWebAPIService.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace InventoryManagementWebAPIService.Controllers
{
    [RoutePrefix("API/ProductData")]
    public class ProductDataController : ApiController
    {

        InventoryDBContext db = new InventoryDBContext();

        [HttpGet]
        [Route("GetProducts")]
        public IHttpActionResult GetProducts(Guid companyId)
        {
            try
            {
                var data = db.Products.Where(x => x.CompanyId == companyId && x.IsActive)
                             .OrderBy(x => x.ProductName)
                             .Select(x => new
                             {
                                 x.ProductId,
                                 x.ProductName,
                                 x.PurchasePrice,
                                 x.CurrentStock
                             })
                             .ToList();

                return Ok(data);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

    }
}
