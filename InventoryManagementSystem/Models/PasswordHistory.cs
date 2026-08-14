using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryManagementSystem.Models
{
    [Table("PasswordHistory")]
    public class PasswordHistory
    {
        
            [Key]
            public int ID { get; set; }

            public Guid UserId { get; set; }

            public string PasswordHash { get; set; }
            public string Password { get; set; }
            public string PasswordType { get; set; }

            public DateTime LastPasswordChangeDate { get; set; }

            public Guid CompanyId { get; set; }

            public Guid? CreatedBy { get; set; }

            public DateTime CreatedDate { get; set; }

            public bool IsActive { get; set; }


    }
}
