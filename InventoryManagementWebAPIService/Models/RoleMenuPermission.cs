using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace InventoryManagementWebAPIService.Models
{
    [Table("RoleMenuPermission")]
    public class RoleMenuPermission
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int RoleMenuPermissionId { get; set; }

        [Required]
        public int CompanyRoleId { get; set; }

        [Required]
        public int MenuId { get; set; }

        [Required]
        public bool CanView { get; set; }

        [Required]
        public bool CanAdd { get; set; }

        [Required]
        public bool CanEdit { get; set; }

        [Required]
        public bool CanDelete { get; set; }

        [Required]
        public DateTime CreatedDate { get; set; }

        public Guid? CreatedBy { get; set; }

        public DateTime? ModifiedDate { get; set; }

        public Guid? ModifiedBy { get; set; }

        [Required]
        public bool IsActive { get; set; }


        // Company Role Mapping
        [ForeignKey("CompanyRoleId")]
        public virtual CompanyRolesMapping CompanyRole { get; set; }

        // Menu
        [ForeignKey("MenuId")]
        public virtual MenusMaster Menu { get; set; }

        public RoleMenuPermission()
        {
            CanView = true;
            CanAdd = false;
            CanEdit = false;
            CanDelete = false;
            IsActive = true;
            CreatedDate = DateTime.Now;
        }
    }
}