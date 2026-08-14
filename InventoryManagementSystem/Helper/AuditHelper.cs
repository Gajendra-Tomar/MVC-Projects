using InventoryManagementSystem.DAL;
using InventoryManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace InventoryManagementSystem.Helper
{
    public static class AuditHelper
    {
        public static void SaveLog(InventoryDBContext db, Guid companyId, Guid userId, string userName, string module, string action,
            string recordId, string oldValue, string newValue, HttpRequestBase request)
        {
            AuditLog log = new AuditLog();

            log.CompanyId = companyId;

            log.UserId = userId;

            log.UserName = userName;

            log.ModuleName = module;

            log.ActionName = action;

            log.RecordId = recordId;

            log.OldValue = oldValue;

            log.NewValue = newValue;

            log.IPAddress = request.UserHostAddress;

            log.BrowserName = request.Browser.Browser + " " + request.Browser.Version;

            log.CreatedDate = DateTime.Now;

            db.AuditLogs.Add(log);

            db.SaveChanges();
        }
    }
}