using InventoryManagementSystem.DAL;
using InventoryManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace InventoryManagementSystem.Helpers
{
    public class MenuHelper
    {
        public static List<Menu> GetMenus(Guid roleId)
        {
            using (InventoryDBContext db = new InventoryDBContext())
            {
                return db.RoleMenuPermissions
                         .Where(x => x.RoleId == roleId &&
                                     x.IsAllowed)
                         .Select(x => x.Menu)
                         .OrderBy(x => x.DisplayOrder)
                         .ToList();
            }
        }
    }
}
