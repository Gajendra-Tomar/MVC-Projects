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
        public Guid UserId { get; set; }

        public string UserName { get; set; }

        public string Password { get; set; }

        [NotMapped]
        public string ConfirmPassword { get; set; }

        public string FullName { get; set; }

        public string RoleId { get; set; }

        public string Email { get; set; }
        public string MobileNo { get; set; }
        public Guid? CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; }
        public DateTime? LastPasswordChangedDate { get; set; }
        public DateTime? LastLoginDate { get; set; }
        public DateTime? LastLockoutDate { get; set; }

        //public string PasswordResetToken { get; set; }

        //public DateTime? TokenExpiry { get; set; }
        public bool IsLockedOut { get; set; }
        public bool EmailVerified { get; set; }
        public bool IsActive { get; set; }

        public Guid CompanyId { get; set; }

        [ForeignKey("CompanyId")]
        public virtual Company Company { get; set; }
        public Guid ModifiedBy { get; set; }
        public DateTime ModifiedDate { get; set; }

    }
}