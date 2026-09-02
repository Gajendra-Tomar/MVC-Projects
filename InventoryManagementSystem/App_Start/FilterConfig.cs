using InventoryManagementSystem.Filters;
using System.Web;
using System.Web.Mvc;

namespace InventoryManagementSystem
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(
            GlobalFilterCollection filters)
        {
            filters.Add(new HandleErrorAttribute());
            filters.Add(new CustomExceptionFilter());
        }
    }

    public class SessionAuthorizeAttribute : AuthorizeAttribute
    {
        protected override bool AuthorizeCore(
            System.Web.HttpContextBase httpContext)
        {
            if (httpContext.Session == null)
                return false;

            if (httpContext.Session["UserId"] == null)
                return false;

            return true;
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
                        message = "Your session has expired. Please login again."
                    },
                    JsonRequestBehavior = JsonRequestBehavior.AllowGet
                };

                return;
            }

            filterContext.Result = new RedirectResult(
                "/Account/Login");
        }
    }
}