using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace InventoryManagementWebAPIService.Models
{
    [Table("ErrorLog")]
    public class ErrorLog
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ErrorId { get; set; }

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

        [Required]
        public DateTime CreatedDate { get; set; }


        public ErrorLog()
        {
            CreatedDate = DateTime.Now;
        }
    }
}