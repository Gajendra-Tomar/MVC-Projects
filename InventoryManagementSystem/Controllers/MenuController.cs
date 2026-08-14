using InventoryManagementSystem.DAL;
using InventoryManagementSystem.Helpers;
using InventoryManagementSystem.Models;
using System;
using System.Web.Mvc;

namespace InventoryManagementSystem.Controllers
{
    [SessionAuthorize]
    public class MenuController : BaseController
    {
        public PartialViewResult Sidebar()
        {
            Guid roleId = (Guid)Session["RoleId"];

            var menus = MenuHelper.GetMenus(roleId);

            return PartialView("_Sidebar", menus);
        }
    }
}
