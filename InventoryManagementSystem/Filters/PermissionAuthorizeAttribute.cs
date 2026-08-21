using InventoryManagementSystem.DAL;
using System;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace InventoryManagementSystem.Filters
{
    public class PermissionAuthorizeAttribute : AuthorizeAttribute
    {
        protected override bool AuthorizeCore(HttpContextBase httpContext)
        {
            if (httpContext.Session["CompanyRoleID"] == null)
                return false;

            int CompanyRoleID = (int)httpContext.Session["CompanyRoleID"];

            string controller = httpContext.Request.RequestContext.RouteData.Values["controller"].ToString();

            string action = httpContext.Request.RequestContext.RouteData.Values["action"].ToString();

            using (InventoryDBContext db = new InventoryDBContext())
            {
                bool hasPermission =
                    (from rp in db.RoleMenuPermissions
                     join m in db.MenusMasters
                     on rp.MenuId equals m.MenuId
                     where rp.CompanyRoleId == CompanyRoleID
                     && rp.IsActive
                     && m.ControllerName == controller
                     && m.ActionName == action
                     select rp).Any();

                return hasPermission;
            }
        }

        protected override void HandleUnauthorizedRequest(AuthorizationContext filterContext)
        {
            filterContext.Result = new RedirectToRouteResult(
                    new System.Web.Routing.RouteValueDictionary
                    {
                        { "controller","Home"},
                        { "action","AccessDenied"}
                    });
        }
    }
}