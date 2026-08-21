using InventoryManagementSystem.DAL;
using InventoryManagementSystem.Models;
using InventoryManagementSystem.Models.ViewModels;
using System.Collections.Generic;
using System.Linq;

namespace InventoryManagementSystem.Helpers
{
    public class MenuHelper
    {
        public static List<MenuPermissionVM> GetMenus(int companyRoleId)
        {
            using (InventoryDBContext db = new InventoryDBContext())
            {
                return db.RoleMenuPermissions
                    .Where(x => x.CompanyRoleId == companyRoleId
                             && x.CanView
                             && x.IsActive
                             && x.Menu.IsActive)
                    .Select(x => new MenuPermissionVM
                    {
                        MenuId = x.Menu.MenuId,
                        MenuName = x.Menu.MenuName,
                        ControllerName = x.Menu.ControllerName,
                        ActionName = x.Menu.ActionName,
                        ParentMenuId = x.Menu.ParentMenuId,
                        MenuIcon = x.Menu.MenuIcon,
                        DisplayOrder = x.Menu.DisplayOrder,

                        CanView = x.CanView,
                        CanAdd = x.CanAdd,
                        CanEdit = x.CanEdit,
                        CanDelete = x.CanDelete
                    })
                    .OrderBy(x => x.DisplayOrder)
                    .ToList();
            }
        }
    }
}
