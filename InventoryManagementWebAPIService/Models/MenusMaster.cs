using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace InventoryManagementWebAPIService.Models
{
    [Table("MenusMaster")]
    public class MenusMaster
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MenuId { get; set; }

        [Required]
        [StringLength(100)]
        public string MenuName { get; set; }

        [Required]
        [StringLength(100)]
        public string ControllerName { get; set; }

        [Required]
        [StringLength(100)]
        public string ActionName { get; set; }

        public int? ParentMenuId { get; set; }

        [StringLength(100)]
        public string MenuIcon { get; set; }

        [Required]
        public int DisplayOrder { get; set; }

        [Required]
        public DateTime CreatedDate { get; set; }

        public Guid? CreatedBy { get; set; }

        public DateTime? ModifiedDate { get; set; }

        public Guid? ModifiedBy { get; set; }

        [Required]
        public bool IsActive { get; set; }


        // Parent Menu
        [ForeignKey("ParentMenuId")]
        public virtual MenusMaster ParentMenu { get; set; }

        // Child Menus
        public virtual ICollection<MenusMaster> ChildMenus { get; set; }

        // Role Permissions
        public virtual ICollection<RoleMenuPermission> RoleMenuPermissions { get; set; }


        public MenusMaster()
        {
            ChildMenus = new HashSet<MenusMaster>();
            RoleMenuPermissions = new HashSet<RoleMenuPermission>();
            IsActive = true;
            CreatedDate = DateTime.Now;
            DisplayOrder = 0;
        }
    }
}