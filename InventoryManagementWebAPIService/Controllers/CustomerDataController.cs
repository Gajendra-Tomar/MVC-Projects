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
    [RoutePrefix("API/CustomerData")]
    public class CustomerDataController : ApiController
    {

        InventoryDBContext db = new InventoryDBContext();

        [HttpGet]
        [Route("GetCustomers")]
        public IHttpActionResult GetCustomers(Guid companyId)
        {
            //var list = db.Customers
            //             .OrderByDescending(x => x.CustomerId)
            //             .ToList();

            var list = db.Customers.Where(x => x.CompanyId == companyId && x.IsActive).ToList();

            return Ok(list);
        }


        [HttpPost]
        [Route("AddCustomer")]
        public IHttpActionResult AddCustomer(Customer model)
        {
            if (string.IsNullOrWhiteSpace(model.CustomerName))
                return BadRequest("Customer Name is required.");

            model.CreatedDate = DateTime.Now;
            model.IsActive = true;

            db.Customers.Add(model);
            db.SaveChanges();

            return Ok("Customer Added Successfully");
        }


        [HttpPut]
        [Route("UpdateCustomer")]
        public IHttpActionResult UpdateCustomer(Customer model)
        {
            var customer = db.Customers.Find(model.CustomerId);

            if (customer == null)
            {
                return NotFound();
            }

            customer.CustomerName = model.CustomerName;
            customer.MobileNo = model.MobileNo;
            customer.Email = model.Email;
            customer.Address = model.Address;
            customer.ModifiedBy = model.ModifiedBy;

            db.SaveChanges();

            return Ok("Customer Updated Successfully");
        }

        [HttpDelete]
        [Route("DeleteCustomer/{id}")]
        public IHttpActionResult DeleteCustomer(int id, Guid companyId, Guid userId)
        {
            //var customer = db.Customers.Find(id);

            var customer = db.Customers.FirstOrDefault(x =>
                x.CustomerId == id &&
                x.CompanyId == companyId &&
                x.IsActive);

            if (customer == null)
            {
                return NotFound();
            }

            customer.IsActive = false;
            customer.ModifiedBy = userId;
            customer.ModifiedDate = DateTime.Now;
            db.SaveChanges();

            return Ok("Customer Deleted Successfully");
        }

        [HttpGet]
        [Route("GetCustomerById/{id}")]
        public IHttpActionResult GetCustomerById(int id, Guid companyId, Guid userId)
        {
            var customer = db.Customers
                             .Where(x => x.CustomerId == id && x.CompanyId == companyId)
                             .Select(x => new
                             {
                                 x.CustomerId,
                                 x.CustomerName,
                                 x.MobileNo,
                                 x.Email,
                                 x.Address
                             })
                             .FirstOrDefault();

            if (customer == null)
            {
                return NotFound();
            }
                
            return Ok(customer);
        }


    }
}

