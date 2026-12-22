using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace InventoryManagementSystem.Models.ViewModels
{
    public class RoleListVM
    {
        public int CompanyRoleId { get; set; }

        public int RoleId { get; set; }

        public string RoleName { get; set; }

        public string Description { get; set; }

        public bool IsSystemRole { get; set; }

        public bool IsActive { get; set; }
    }
}