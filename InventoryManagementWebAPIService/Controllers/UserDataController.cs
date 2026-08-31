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
            {
                return BadRequest("Customer Name is required.");
            }
            else if (db.Users.Any(x => x.Email == model.Email))
            {
                return BadRequest("Email already exists.");
            }
            else if (db.Users.Any(x => x.MobileNo == model.MobileNo))
            {
                return BadRequest("Mobile already exists.");
            }
            else if (db.Users.Any(x => x.UserName == model.UserName))
            {
                return BadRequest("Username already exists.");
            }

            model.CreatedDate = DateTime.Now;
            model.CreatedBy = model.CreatedBy;
            model.CompanyId = model.CompanyId;
            model.CompanyRoleId = model.CompanyRoleId;
            model.IsActive = true;

            db.Users.Add(model);
            db.SaveChanges();

            return Ok("User Added Successfully");
        }


        [HttpPut]
        [Route("UpdateUser")]
        public IHttpActionResult UpdateUser(User model)
        {
            var user = db.Users.FirstOrDefault(x => x.UserId == model.UserId);

            if (user == null)
            {
                return NotFound();
            }
            else if (db.Users.Any(x => x.UserId != model.UserId && x.UserName == model.UserName))
            {
                return BadRequest("User Name already exists.");
            }
            else if (db.Users.Any(x => x.UserId != model.UserId && x.MobileNo == model.MobileNo))
            {
                return BadRequest("Email already exists.");
            }
            else if (db.Users.Any(x => x.UserId != model.UserId && x.Email == model.Email))
            {
                return BadRequest("Email already exists.");
            }

            user.UserName = model.UserName;
            user.MobileNo = model.MobileNo;
            user.Email = model.Email;

            //user.UserName = model.UserName;
            user.FullName = model.FullName;
            //user.RoleId = model.RoleId;
            user.CompanyRoleId = model.CompanyRoleId;
            user.ModifiedBy = model.ModifiedBy;
            user.ModifiedDate = DateTime.Now;
            user.CompanyId = model.CompanyId;
            user.IsActive = model.IsActive;

            db.SaveChanges();

            return Ok("User Updated Successfully");
        }


    }
}

