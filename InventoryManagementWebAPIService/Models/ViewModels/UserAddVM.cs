using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace InventoryManagementWebAPIService.Models.ViewModels
{
    public class UserAddVM
    {
        [Required(ErrorMessage = "User Name is required.")]
        [StringLength(100)]
        [RegularExpression(@"^[a-zA-Z0-9_]+$", ErrorMessage = "Only letters, numbers and underscore (_) allowed.")]
        public string UserName { get; set; }


        [Required(ErrorMessage = "Password is required.")]
        [StringLength(16, MinimumLength = 8, ErrorMessage = "Password must be between 8 and 16 characters.")]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,16}$", ErrorMessage = "Password must be 8-16 characters and contain at least one uppercase letter, one lowercase letter, one number and one special character.")]
        public string Password { get; set; }


        [Required(ErrorMessage = "Confirm Password is required.")]
        [Compare("Password", ErrorMessage = "Password and Confirm Password do not match.")]
        public string ConfirmPassword { get; set; }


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


        public bool IsActive { get; set; } = true;
    }
}