using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InventoryManagementSystem.Models
{
    [Table("PasswordHistory")]
    public class PasswordHistory
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID { get; set; }

        [Required]
        public Guid UserId { get; set; }

        [Required]
        [StringLength(500)]
        public string PasswordHash { get; set; }
        public string Password { get; set; }
        public string PasswordType { get; set; }

        [Required]
        public DateTime LastPasswordChangeDate { get; set; }

        [Required]
        public Guid CompanyId { get; set; }

        [Required]
        public DateTime CreatedDate { get; set; }

        public Guid? CreatedBy { get; set; }

        [Required]
        public bool IsActive { get; set; }


        // User
        [ForeignKey("UserId")]
        public virtual User User { get; set; }

        // Company
        [ForeignKey("CompanyId")]
        public virtual Company Company { get; set; }


        public PasswordHistory()
        {
            LastPasswordChangeDate = DateTime.Now;
            CreatedDate = DateTime.Now;
            IsActive = true;
        }
    }
}