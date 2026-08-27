using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InventoryManagementSystem.Models
{
    [Table("Users")]
    public class User
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid UserId { get; set; }

        [Required]
        [StringLength(100)]
        public string UserName { get; set; }

        [Required]
        [StringLength(500)]
        public string Password { get; set; }

        [NotMapped]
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

