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
        public IHttpActionResult GetCustomers()
        {
            var list = db.Customers
                         .OrderByDescending(x => x.CustomerId)
                         .ToList();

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
                return NotFound();

            customer.CustomerName = model.CustomerName;
            customer.MobileNo = model.MobileNo;
            customer.Email = model.Email;
            customer.Address = model.Address;

            db.SaveChanges();

            return Ok("Customer Updated Successfully");
        }

        [HttpDelete]
        [Route("DeleteCustomer/{id}")]
        public IHttpActionResult DeleteCustomer(int id)
        {
            var customer = db.Customers.Find(id);

            if (customer == null)
                return NotFound();

            db.Customers.Remove(customer);
            db.SaveChanges();

            return Ok("Customer Deleted Successfully");
        }

        [HttpGet]
        [Route("GetCustomerById/{id}")]
        public IHttpActionResult GetCustomerById(int id)
        {
            var customer = db.Customers
                             .Where(x => x.CustomerId == id)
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
                return NotFound();

            return Ok(customer);
        }


    }
}
