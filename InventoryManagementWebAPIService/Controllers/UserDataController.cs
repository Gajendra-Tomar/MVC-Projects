using InventoryManagementWebAPIService.DAL;
using InventoryManagementWebAPIService.Models;
using System;
using System.Linq;
using System.Web.Http;

namespace InventoryManagementWebAPIService.Controllers
{
    [RoutePrefix("API/UserData")]
    public class UserDataController : ApiController
    {
        private readonly InventoryDBContext db = new InventoryDBContext();


        // =========================================================
        // ADD USER
        // =========================================================

        [HttpPost]
        [Route("AddUser")]
        public IHttpActionResult AddUser(User model)
        {
            try
            {
                if (model == null)
                {
                    return BadRequest("Invalid user data.");
                }


                // -----------------------------
                // USERNAME
                // -----------------------------

                if (string.IsNullOrWhiteSpace(model.UserName))
                {
                    return BadRequest("User Name is required.");
                }

                model.UserName = model.UserName.Trim();


                // -----------------------------
                // FULL NAME
                // -----------------------------

                if (string.IsNullOrWhiteSpace(model.FullName))
                {
                    return BadRequest("Full Name is required.");
                }

                model.FullName = model.FullName.Trim();


                // -----------------------------
                // EMAIL
                // -----------------------------

                if (string.IsNullOrWhiteSpace(model.Email))
                {
                    return BadRequest("Email is required.");
                }

                model.Email = model.Email.Trim();


                // -----------------------------
                // MOBILE
                // -----------------------------

                if (string.IsNullOrWhiteSpace(model.MobileNo))
                {
                    return BadRequest("Mobile No is required.");
                }

                model.MobileNo = model.MobileNo.Trim();


                // -----------------------------
                // COMPANY
                // -----------------------------

                if (model.CompanyId == Guid.Empty)
                {
                    return BadRequest("Company is required.");
                }


                // -----------------------------
                // ROLE
                // -----------------------------

                if (model.CompanyRoleId <= 0)
                {
                    return BadRequest("Role is required.");
                }


                bool roleExists = db.CompanyRolesMappings.Any(
                    x => x.CompanyRoleId == model.CompanyRoleId
                         && x.CompanyId == model.CompanyId
                         && x.IsActive
                );

                if (!roleExists)
                {
                    return BadRequest("Invalid role selected.");
                }


                // -----------------------------
                // PASSWORD
                // -----------------------------

                if (string.IsNullOrWhiteSpace(model.Password))
                {
                    return BadRequest("Password is required.");
                }


                // -----------------------------
                // DUPLICATE USERNAME
                // -----------------------------

                bool usernameExists = db.Users.Any(
                    x => x.CompanyId == model.CompanyId
                         && x.UserName == model.UserName
                );

                if (usernameExists)
                {
                    return BadRequest("Username already exists.");
                }


                // -----------------------------
                // DUPLICATE EMAIL
                // -----------------------------

                bool emailExists = db.Users.Any(
                    x => x.CompanyId == model.CompanyId
                         && x.Email == model.Email
                );

                if (emailExists)
                {
                    return BadRequest("Email already exists.");
                }


                // -----------------------------
                // DUPLICATE MOBILE
                // -----------------------------

                bool mobileExists = db.Users.Any(
                    x => x.CompanyId == model.CompanyId
                         && x.MobileNo == model.MobileNo
                );

                if (mobileExists)
                {
                    return BadRequest("Mobile already exists.");
                }


                // -----------------------------
                // CREATE USER
                // -----------------------------

                model.UserId = Guid.NewGuid();

                model.CreatedDate = DateTime.Now;

                model.IsLockedOut = false;

                model.EmailVerified = false;

                model.IsActive = true;


                db.Users.Add(model);

                db.SaveChanges();


                return Ok(new
                {
                    success = true,
                    message = "User Added Successfully.",
                    UserId = model.UserId
                });
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }



        // =========================================================
        // UPDATE USER
        // =========================================================

        [HttpPut]
        [Route("UpdateUser")]
        public IHttpActionResult UpdateUser(User model)
        {
            try
            {
                if (model == null)
                {
                    return BadRequest("Invalid user data.");
                }


                if (model.UserId == Guid.Empty)
                {
                    return BadRequest("User Id is required.");
                }


                // -----------------------------
                // FIND USER
                // -----------------------------

                var user = db.Users.FirstOrDefault(
                    x => x.UserId == model.UserId
                );

                if (user == null)
                {
                    return NotFound();
                }


                // -----------------------------
                // COMPANY SECURITY CHECK
                // -----------------------------

                if (user.CompanyId != model.CompanyId)
                {
                    return BadRequest("Invalid company.");
                }


                // -----------------------------
                // USERNAME
                // -----------------------------

                if (string.IsNullOrWhiteSpace(model.UserName))
                {
                    return BadRequest("User Name is required.");
                }

                model.UserName = model.UserName.Trim();


                // -----------------------------
                // FULL NAME
                // -----------------------------

                if (string.IsNullOrWhiteSpace(model.FullName))
                {
                    return BadRequest("Full Name is required.");
                }

                model.FullName = model.FullName.Trim();


                // -----------------------------
                // EMAIL
                // -----------------------------

                if (string.IsNullOrWhiteSpace(model.Email))
                {
                    return BadRequest("Email is required.");
                }

                model.Email = model.Email.Trim();


                // -----------------------------
                // MOBILE
                // -----------------------------

                if (string.IsNullOrWhiteSpace(model.MobileNo))
                {
                    return BadRequest("Mobile No is required.");
                }

                model.MobileNo = model.MobileNo.Trim();


                // -----------------------------
                // ROLE
                // -----------------------------

                if (model.CompanyRoleId <= 0)
                {
                    return BadRequest("Role is required.");
                }


                bool roleExists = db.CompanyRolesMappings.Any(
                    x => x.CompanyRoleId == model.CompanyRoleId
                         && x.CompanyId == user.CompanyId
                         && x.IsActive
                );

                if (!roleExists)
                {
                    return BadRequest("Invalid role selected.");
                }


                // -----------------------------
                // DUPLICATE USERNAME
                // -----------------------------

                bool usernameExists = db.Users.Any(
                    x => x.UserId != model.UserId
                         && x.CompanyId == user.CompanyId
                         && x.UserName == model.UserName
                );

                if (usernameExists)
                {
                    return BadRequest("Username already exists.");
                }


                // -----------------------------
                // DUPLICATE EMAIL
                // -----------------------------

                bool emailExists = db.Users.Any(
                    x => x.UserId != model.UserId
                         && x.CompanyId == user.CompanyId
                         && x.Email == model.Email
                );

                if (emailExists)
                {
                    return BadRequest("Email already exists.");
                }


                // -----------------------------
                // DUPLICATE MOBILE
                // -----------------------------

                bool mobileExists = db.Users.Any(
                    x => x.UserId != model.UserId
                         && x.CompanyId == user.CompanyId
                         && x.MobileNo == model.MobileNo
                );

                if (mobileExists)
                {
                    return BadRequest("Mobile already exists.");
                }


                // -----------------------------
                // UPDATE BASIC INFORMATION
                // -----------------------------

                user.UserName = model.UserName;

                user.FullName = model.FullName;

                user.Email = model.Email;

                user.MobileNo = model.MobileNo;

                user.CompanyRoleId = model.CompanyRoleId;

                user.IsActive = model.IsActive;

                user.ModifiedBy = model.ModifiedBy;

                user.ModifiedDate = DateTime.Now;


                // -----------------------------
                // PASSWORD
                // -----------------------------

                // Agar Edit ke time password diya hai
                // tabhi password change hoga.

                if (!string.IsNullOrWhiteSpace(model.Password))
                {
                    user.Password = model.Password;

                    user.LastPasswordChangedDate = DateTime.Now;
                }


                db.SaveChanges();


                return Ok(new
                {
                    success = true,
                    message = "User Updated Successfully."
                });
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }
    }
}