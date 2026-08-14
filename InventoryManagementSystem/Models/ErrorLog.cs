using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InventoryManagementSystem.Models
{
    [Table("ErrorLog")]
    public class ErrorLog
    {
        [Key]
        public Guid ErrorId { get; set; }

        public Guid? CompanyId { get; set; }

        public Guid? UserId { get; set; }

        [StringLength(100)]
        public string UserName { get; set; }

        [StringLength(100)]
        public string ControllerName { get; set; }

        [StringLength(100)]
        public string ActionName { get; set; }

        [StringLength(20)]
        public string HttpMethod { get; set; }

        [StringLength(500)]
        public string Url { get; set; }

        public string ErrorMessage { get; set; }

        public string StackTrace { get; set; }

        public string InnerException { get; set; }

        [StringLength(100)]
        public string IPAddress { get; set; }

        [StringLength(300)]
        public string BrowserName { get; set; }

        public DateTime CreatedDate { get; set; }
    }
}