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
            int CompanyRoleID = (int)Session["CompanyRoleID"];

            var menus = MenuHelper.GetMenus(CompanyRoleID);

            //return PartialView("_Sidebar", menus);
            return PartialView("Sidebar", menus);
        }
    }
}
