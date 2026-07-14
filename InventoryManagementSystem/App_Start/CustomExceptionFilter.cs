using System;
using System.Web.Mvc;

namespace InventoryManagementSystem.Filters
{
    public class CustomExceptionFilter : HandleErrorAttribute
    {

        public override void OnException(ExceptionContext filterContext)
        {
            if (!filterContext.ExceptionHandled)
            {

                Exception ex = filterContext.Exception;


                // Error log yaha save kar sakte ho


                filterContext.ExceptionHandled = true;


                filterContext.Result =
                    new ViewResult
                    {
                        ViewName = "Error"
                    };

            }


            base.OnException(filterContext);
        }

    }
}