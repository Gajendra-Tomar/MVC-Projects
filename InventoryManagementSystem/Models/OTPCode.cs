using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InventoryManagementSystem.Models
{
    [Table("OTPCode")]
    public class OTPCode
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int OTPId { get; set; }

        [Required]
        public Guid UserId { get; set; }

        [Required]
        [StringLength(10)]
        public string OTP { get; set; }

        [Required]
        [StringLength(30)]
        public string OTPType { get; set; }
        public string Email { get; set; }
        public string MobileNo { get; set; }

        [Required]
        public DateTime ExpiryDate { get; set; }

        [Required]
        public bool IsVerified { get; set; }
        public bool IsEmailOtpSend { get; set; }

        [Required]
        public Guid CompanyId { get; set; }

        [Required]
        public DateTime CreatedDate { get; set; }

        public Guid? CreatedBy { get; set; }

        [Required]
        public bool IsActive { get; set; }


        public OTPCode()
        {
            IsVerified = false;
            IsActive = true;
            CreatedDate = DateTime.Now;
        }
    }
}