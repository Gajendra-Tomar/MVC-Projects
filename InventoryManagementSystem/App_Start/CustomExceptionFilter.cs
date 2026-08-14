using InventoryManagementSystem.DAL;
using InventoryManagementSystem.Models;
using System;
using System.Web.Mvc;

namespace InventoryManagementSystem.Filters
{
    public class CustomExceptionFilter : FilterAttribute, IExceptionFilter
    {
        public void OnException(ExceptionContext filterContext)
        {
            try
            {
                using (InventoryDBContext db = new InventoryDBContext())
                {
                    ErrorLog log = new ErrorLog();

                    // Session Data
                    if (filterContext.HttpContext.Session != null)
                    {
                        if (filterContext.HttpContext.Session["CompanyId"] != null)
                            log.CompanyId = (Guid)filterContext.HttpContext.Session["CompanyId"];

                        if (filterContext.HttpContext.Session["UserId"] != null)
                            log.UserId = (Guid)filterContext.HttpContext.Session["UserId"];

                        log.UserName = filterContext.HttpContext.Session["UserName"]?.ToString();
                    }

                    // Controller & Action
                    log.ControllerName =
                        filterContext.RouteData.Values["controller"]?.ToString();

                    log.ActionName =
                        filterContext.RouteData.Values["action"]?.ToString();

                    // Request Details
                    log.HttpMethod =
                        filterContext.HttpContext.Request.HttpMethod;

                    log.Url =
                        filterContext.HttpContext.Request.Url?.ToString();

                    // Exception
                    log.ErrorMessage =
                        filterContext.Exception.Message;

                    log.StackTrace =
                        filterContext.Exception.StackTrace;

                    log.InnerException =
                        filterContext.Exception.InnerException?.ToString();

                    // Client Information
                    log.IPAddress =
                        filterContext.HttpContext.Request.UserHostAddress;

                    log.BrowserName =
                        filterContext.HttpContext.Request.Browser.Browser +
                        " " +
                        filterContext.HttpContext.Request.Browser.Version;

                    log.CreatedDate =
                        DateTime.Now;

                    db.ErrorLogs.Add(log);

                    db.SaveChanges();
                }
            }
            catch
            {
                // Agar ErrorLog save karte time bhi exception aa jaye
                // to application crash nahi honi chahiye.
            }

            filterContext.ExceptionHandled = true;

            if (filterContext.HttpContext.Request.IsAjaxRequest())
            {
                filterContext.Result = new JsonResult
                {
                    JsonRequestBehavior = JsonRequestBehavior.AllowGet,
                    Data = new
                    {
                        success = false,
                        message = "Something went wrong. Please contact administrator."
                    }
                };
            }
            else
            {
                filterContext.Result = new ViewResult
                {
                    ViewName = "~/Views/Shared/Error.cshtml"
                };
            }

        }
    }
}