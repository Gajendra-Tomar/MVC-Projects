using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InventoryManagementSystem.Models
{
    [Table("AuditLog")]
    public class AuditLog
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int AuditId { get; set; }

        public Guid? CompanyId { get; set; }

        public Guid? UserId { get; set; }

        [StringLength(100)]
        public string UserName { get; set; }

        [StringLength(100)]
        public string ModuleName { get; set; }

        [StringLength(100)]
        public string ActionName { get; set; }

        [StringLength(100)]
        public string RecordId { get; set; }

        public string OldValue { get; set; }

        public string NewValue { get; set; }

        [StringLength(100)]
        public string IPAddress { get; set; }

        [StringLength(300)]
        public string BrowserName { get; set; }

        [Required]
        public DateTime CreatedDate { get; set; }


        public AuditLog()
        {
            CreatedDate = DateTime.Now;
        }
    }
}
