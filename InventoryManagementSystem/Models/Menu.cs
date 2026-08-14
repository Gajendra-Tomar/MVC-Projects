using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InventoryManagementSystem.Models
{
    [Table("Menus")]
    public class Menu
    {
        [Key]
        public Guid MenuId { get; set; }

        public string MenuName { get; set; }

        public string ControllerName { get; set; }

        public string ActionName { get; set; }

        public Guid? ParentMenuId { get; set; }

        public string MenuIcon { get; set; }

        public int DisplayOrder { get; set; }

        public bool IsActive { get; set; }
    }
}