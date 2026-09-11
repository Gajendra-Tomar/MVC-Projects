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
        public IHttpActionResult GetSuppliers(Guid companyId)
        {
            var list = db.Suppliers
                .Where(x => x.CompanyId == companyId)
                .OrderByDescending(x => x.SupplierId)
                .Select(x => new
                {
                    x.SupplierId,
                    x.SupplierName,
                    x.ContactNo,
                    x.Email,
                    x.Address,
                    x.CompanyId,
                    x.CreatedDate,
                    x.CreatedBy,
                    x.ModifiedDate,
                    x.ModifiedBy,
                    x.IsActive
                })
                .ToList();

            return Ok(list);
        }


        [HttpPost]
        [Route("AddSupplier")]
        public IHttpActionResult AddSupplier(Supplier model)
        {
            if (string.IsNullOrWhiteSpace(model.SupplierName))
                return BadRequest("Supplier Name is required.");

            model.CreatedBy = model.CreatedBy;
            model.CreatedDate = DateTime.Now;
            model.CompanyId = model.CompanyId;
            model.IsActive = true;

            db.Suppliers.Add(model);
            db.SaveChanges();

            return Ok("Supplier Added Successfully");
        }

        [HttpPut]
        [Route("UpdateSupplier")]
        public IHttpActionResult UpdateSupplier(Supplier model)
        {
            var supplier = db.Suppliers.FirstOrDefault(x => x.CompanyId == model.CompanyId && x.SupplierId == model.SupplierId);

            if (supplier == null)
                return NotFound();

            supplier.SupplierName = model.SupplierName;
            supplier.ContactNo = model.ContactNo;
            supplier.Email = model.Email;
            supplier.Address = model.Address;
            supplier.CompanyId = model.CompanyId;
            supplier.ModifiedBy = model.ModifiedBy;
            supplier.ModifiedDate = DateTime.Now;
            supplier.IsActive = true;

            db.SaveChanges();

            return Ok("Supplier Updated Successfully");
        }

        [HttpDelete]
        [Route("DeleteSupplier")]
        public IHttpActionResult DeleteSupplier(Guid companyId, int id, Guid userId)
        {
            var supplier = db.Suppliers.FirstOrDefault(x => x.SupplierId == id && x.CompanyId == companyId && x.IsActive);

            if (supplier == null)
                return NotFound();

            supplier.IsActive = false;

            supplier.ModifiedBy = userId;

            supplier.ModifiedDate = DateTime.Now;

            db.SaveChanges();

            return Ok("Supplier Deleted Successfully");
        }


    }
}
