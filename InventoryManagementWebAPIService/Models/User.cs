using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace InventoryManagementWebAPIService.Models
{
    [Table("Users")]
    public class User
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid UserId { get; set; }

        [StringLength(100)]
        [Required(ErrorMessage = "User Name is required.")]
        [RegularExpression(@"^[a-zA-Z0-9_]+$", ErrorMessage = "Only letters, numbers and underscore (_) allowed.")]
        public string UserName { get; set; }


        [Required(ErrorMessage = "Password is required.")]
        [StringLength(16, MinimumLength = 8, ErrorMessage = "Password must be between 8 and 16 characters.")]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^a-zA-Z0-9])\S{8,16}$", ErrorMessage = "Password must be 8-16 characters and contain at least one uppercase letter, one lowercase letter, one number and one special character.")]
        public string Password { get; set; }

        [NotMapped]
        [Required(ErrorMessage = "Confirm Password is required.")]
        [Compare("Password", ErrorMessage = "Password and Confirm Password do not match.")]
        public string ConfirmPassword { get; set; }

        [Required]
        [StringLength(200)]
        public string FullName { get; set; }

        [Required]
        public int CompanyRoleId { get; set; }

        [Required]
        [StringLength(100)]
        public string Email { get; set; }

        [Required]
        [StringLength(50)]
        public string MobileNo { get; set; }

        public DateTime? LastLoginDate { get; set; }

        public DateTime? LastLockoutDate { get; set; }

        public DateTime? LastPasswordChangedDate { get; set; }

        [Required]
        public bool IsLockedOut { get; set; }

        [Required]
        public bool EmailVerified { get; set; }

        [Required]
        public Guid CompanyId { get; set; }

        [Required]
        public DateTime CreatedDate { get; set; }

        public Guid? CreatedBy { get; set; }

        public DateTime? ModifiedDate { get; set; }

        public Guid? ModifiedBy { get; set; }

        [Required]
        public bool IsActive { get; set; }


        // Company
        [ForeignKey("CompanyId")]
        public virtual Company Company { get; set; }

        // Company Role
        [ForeignKey("CompanyRoleId")]
        public virtual CompanyRolesMapping CompanyRole { get; set; }


        public User()
        {
            IsLockedOut = false;
            EmailVerified = false;
            IsActive = true;
            CreatedDate = DateTime.Now;
        }
    }
}