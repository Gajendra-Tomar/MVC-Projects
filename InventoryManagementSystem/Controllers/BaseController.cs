using System;
using System.Web.Mvc;

namespace InventoryManagementSystem.Controllers
{
    [SessionAuthorize]
    public class BaseController : Controller
    {
        protected Guid CurrentUserId
        {
            get
            {
                return Session["UserId"] != null
                    ? (Guid)Session["UserId"]
                    : Guid.Empty;
            }
        }

        protected Guid CurrentCompanyId
        {
            get
            {
                return Session["CompanyId"] != null
                    ? (Guid)Session["CompanyId"]
                    : Guid.Empty;
            }
        }

        protected Guid CurrentRoleId
        {
            get
            {
                return Session["CompanyRoleID"] != null
                    ? (Guid)Session["CompanyRoleID"]
                    : Guid.Empty;
            }
        }

        protected string CurrentUserName
        {
            get
            {
                return Session["UserName"]?.ToString();
            }
        }

        protected string CurrentRole
        {
            get
            {
                return Session["Role"]?.ToString();
            }
        }
    }
}