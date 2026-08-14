using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InventoryManagementSystem.Models
{
    [Table("RoleMenuPermission")]
    public class RoleMenuPermission
    {
        [Key]
        public Guid RoleMenuPermissionId { get; set; }

        public Guid RoleId { get; set; }

        public Guid MenuId { get; set; }

        public bool IsAllowed { get; set; }

        public DateTime CreatedDate { get; set; }

        public Guid? CreatedBy { get; set; }

        [ForeignKey("RoleId")]
        public virtual Role Role { get; set; }

        [ForeignKey("MenuId")]
        public virtual Menu Menu { get; set; }
    }
}
