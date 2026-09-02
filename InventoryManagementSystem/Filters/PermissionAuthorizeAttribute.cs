using InventoryManagementSystem.DAL;
using System;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace InventoryManagementSystem.Filters
{
    public class PermissionAuthorizeAttribute : AuthorizeAttribute
    {
        private readonly string _menuName;
        private readonly PermissionType _permissionType;

        public PermissionAuthorizeAttribute(
            string menuName,
            PermissionType permissionType)
        {
            _menuName = menuName;
            _permissionType = permissionType;
        }

        protected override bool AuthorizeCore(HttpContextBase httpContext)
        {
            // Session check
            if (httpContext.Session == null)
                return false;

            // CompanyRoleId check
            if (httpContext.Session["CompanyRoleID"] == null)
                return false;

            int companyRoleId;

            if (!int.TryParse(
                httpContext.Session["CompanyRoleID"].ToString(),
                out companyRoleId))
            {
                return false;
            }

            // Menu name check
            if (string.IsNullOrWhiteSpace(_menuName))
                return false;

            using (InventoryDBContext db = new InventoryDBContext())
            {
                var permission = (
                    from rpm in db.RoleMenuPermissions
                    join menu in db.MenusMasters
                        on rpm.MenuId equals menu.MenuId
                    where rpm.CompanyRoleId == companyRoleId
                          && rpm.IsActive
                          && menu.IsActive
                          && menu.MenuName == _menuName
                    select rpm
                ).FirstOrDefault();

                if (permission == null)
                    return false;

                switch (_permissionType)
                {
                    case PermissionType.View:
                        return permission.CanView;

                    case PermissionType.Add:
                        return permission.CanAdd;

                    case PermissionType.Edit:
                        return permission.CanEdit;

                    case PermissionType.Delete:
                        return permission.CanDelete;

                    default:
                        return false;
                }
            }
        }

        protected override void HandleUnauthorizedRequest(
            AuthorizationContext filterContext)
        {
            bool isAjax =
                filterContext.HttpContext.Request.IsAjaxRequest();

            if (isAjax)
            {
                filterContext.Result = new JsonResult
                {
                    Data = new
                    {
                        success = false,
                        message = "You do not have permission to perform this action."
                    },
                    JsonRequestBehavior = JsonRequestBehavior.AllowGet
                };

                return;
            }

            filterContext.Result = new RedirectToRouteResult(
                new System.Web.Routing.RouteValueDictionary
                {
                    { "controller", "Home" },
                    { "action", "AccessDenied" }
                });
        }
    }
}