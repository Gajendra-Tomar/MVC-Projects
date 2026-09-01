using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace InventoryManagementWebAPIService.Models
{
    [Table("CompanyRolesMapping")]
    public class CompanyRolesMapping
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int CompanyRoleId { get; set; }

        [Required]
        public Guid CompanyId { get; set; }

        [Required]
        public int RoleId { get; set; }

        [Required]
        public bool IsActive { get; set; } = true;

        [Required]
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public Guid? CreatedBy { get; set; }

        public DateTime? ModifiedDate { get; set; }

        public Guid? ModifiedBy { get; set; }


        // Navigation Properties

        //[ForeignKey("CompanyId")]
        //public virtual Company Company { get; set; }

        //[ForeignKey("RoleId")]
        //public virtual RolesMaster Role { get; set; }

        public virtual Company Company { get; set; }

        [ForeignKey("RoleId")]
        public virtual RolesMaster RolesMaster { get; set; }

        public virtual ICollection<RoleMenuPermission> RoleMenuPermissions { get; set; }

    }
}