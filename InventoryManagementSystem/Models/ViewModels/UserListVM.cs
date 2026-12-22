using System;
using System.ComponentModel.DataAnnotations;

namespace InventoryManagementSystem.Models.ViewModels
{
    public class UserListVM
    {
        public Guid UserId { get; set; }

        [Required]
        [StringLength(100)]
        [RegularExpression(@"^[a-zA-Z0-9_]+$", ErrorMessage = "User Name can contain only letters, numbers and underscore (_).")]
        public string UserName { get; set; }

        public string FullName { get; set; }

        public string Email { get; set; }

        public string MobileNo { get; set; }

        public int CompanyRoleId { get; set; }

        public int RoleId { get; set; }

        public string RoleName { get; set; }

        public bool IsLockedOut { get; set; }

        public bool EmailVerified { get; set; }

        public bool IsActive { get; set; }

        public DateTime? LastLoginDate { get; set; }

        public DateTime CreatedDate { get; set; }
    }
}
