using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InventoryManagementSystem.Models
{

    [Table("OTPCode")]
    public class OTPCode
    {

        [Key]
        public int OTPId { get; set; }


        public Guid UserId { get; set; }


        public string Email { get; set; }


        public string MobileNo { get; set; }


        public string OTP { get; set; }


        public string OTPType { get; set; }


        public bool IsVerified { get; set; }
        public bool IsActive { get; set; }


        public DateTime ExpiryDate { get; set; }


        public DateTime CreatedDate { get; set; }

        public Guid CompanyId { get; set; }

        public Guid? CreatedBy { get; set; }

    }

}
