using InventoryManagementWebAPIService.DAL;
using InventoryManagementWebAPIService.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace InventoryManagementWebAPIService.Controllers
{
    [RoutePrefix("API/SupplierData")]
    public class SupplierDataController : ApiController
    {

        InventoryDBContext db = new InventoryDBContext();

        [HttpGet]
        [Route("GetSuppliers")]
        public IHttpActionResult GetSuppliers()
        {
            var list = db.Suppliers
                         .OrderByDescending(x => x.SupplierId)
                         .ToList();

            return Ok(list);
        }

        [HttpPost]
        [Route("AddSupplier")]
        public IHttpActionResult AddSupplier(Supplier model)
        {
            if (string.IsNullOrWhiteSpace(model.SupplierName))
                return BadRequest("Supplier Name is required.");

            model.CreatedDate = DateTime.Now;
            model.IsActive = true;

            db.Suppliers.Add(model);
            db.SaveChanges();

            return Ok("Supplier Added Successfully");
        }

        [HttpPut]
        [Route("UpdateSupplier")]
        public IHttpActionResult UpdateSupplier(Supplier model)
        {
            var supplier = db.Suppliers.Find(model.SupplierId);

            if (supplier == null)
                return NotFound();

            supplier.SupplierName = model.SupplierName;
            supplier.ContactNo = model.ContactNo;
            supplier.Email = model.Email;
            supplier.Address = model.Address;

            db.SaveChanges();

            return Ok("Supplier Updated Successfully");
        }

        [HttpDelete]
        [Route("DeleteSupplier/{id}")]
        public IHttpActionResult DeleteSupplier(int id)
        {
            var supplier = db.Suppliers.Find(id);

            if (supplier == null)
                return NotFound();

            db.Suppliers.Remove(supplier);
            db.SaveChanges();

            return Ok("Supplier Deleted Successfully");
        }


    }
}
