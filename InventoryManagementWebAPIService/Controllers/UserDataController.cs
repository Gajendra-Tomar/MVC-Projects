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
    public class UserDataController : ApiController
    {
        InventoryDBContext db = new InventoryDBContext();

        [HttpPost]
        [Route("AddUser")]
        public IHttpActionResult AddUser(User model)
        {
            if (string.IsNullOrWhiteSpace(model.UserName))
                return BadRequest("Customer Name is required.");

            model.CreatedDate = DateTime.Now;
            model.IsActive = true;

            db.Customers.Add(model);
            db.SaveChanges();

            return Ok("User Added Successfully");
        }


        [HttpPut]
        [Route("UpdateUser")]
        public IHttpActionResult UpdateUser(User model)
        {
            var user = db.Users.Find(model.UserId);

            if (user == null)
                return NotFound();

            user.UserName = model.UserName;
            user.MobileNo = model.MobileNo;
            user.Email = model.Email;

            db.SaveChanges();

            return Ok("User Updated Successfully");
        }

    }
}
