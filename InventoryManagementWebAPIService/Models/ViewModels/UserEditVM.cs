using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace InventoryManagementWebAPIService.Models.ViewModels
{
    public class UserEditVM
    {
        [Required]
        public Guid UserId { get; set; }


        [Required(ErrorMessage = "User Name is required.")]
        [StringLength(100)]
        [RegularExpression(@"^[a-zA-Z0-9_]+$", ErrorMessage = "Only letters, numbers and underscore (_) allowed.")]
        public string UserName { get; set; }


        [Required(ErrorMessage = "Full Name is required.")]
        [StringLength(200)]
        public string FullName { get; set; }


        [Required(ErrorMessage = "Role is required.")]
        public int CompanyRoleId { get; set; }


        [Required(ErrorMessage = "Email is required.")]
        [StringLength(100)]
        [EmailAddress(ErrorMessage = "Invalid email address.")]
        public string Email { get; set; }


        [Required(ErrorMessage = "Mobile number is required.")]
        [StringLength(50)]
        public string MobileNo { get; set; }


        public bool IsActive { get; set; }
    }
}