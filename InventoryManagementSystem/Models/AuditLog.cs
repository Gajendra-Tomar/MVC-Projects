using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace InventoryManagementSystem.Models
{
    [Table("AuditLog")]
    public class AuditLog
    {
        [Key]
        public Guid AuditId { get; set; }

        public Guid CompanyId { get; set; }

        public Guid UserId { get; set; }

        public string UserName { get; set; }

        public string ModuleName { get; set; }

        public string ActionName { get; set; }

        public string RecordId { get; set; }

        public string OldValue { get; set; }

        public string NewValue { get; set; }

        public string IPAddress { get; set; }

        public string BrowserName { get; set; }

        public DateTime CreatedDate { get; set; }
    }
}