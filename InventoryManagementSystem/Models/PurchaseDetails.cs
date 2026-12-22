using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InventoryManagementSystem.Models
{
    [Table("PurchaseDetail")]
    public class PurchaseDetail
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int PurchaseDetailId { get; set; }

        [Required]
        public int PurchaseId { get; set; }

        [Required]
        public int ProductId { get; set; }

        [Required]
        [Column(TypeName = "decimal")]
        public decimal Qty { get; set; }

        [Required]
        [Column(TypeName = "decimal")]
        public decimal Rate { get; set; }

        [Required]
        [Column(TypeName = "decimal")]
        public decimal Amount { get; set; }

        [Required]
        public Guid CompanyId { get; set; }

        [Required]
        public DateTime CreatedDate { get; set; }

        public Guid? CreatedBy { get; set; }

        public DateTime? ModifiedDate { get; set; }

        public Guid? ModifiedBy { get; set; }

        [Required]
        public bool IsActive { get; set; }


        // Purchase
        [ForeignKey("PurchaseId")]
        public virtual Purchase Purchase { get; set; }

        // Product
        [ForeignKey("ProductId")]
        public virtual Product Product { get; set; }

        // Company
        [ForeignKey("CompanyId")]
        public virtual Company Company { get; set; }


        public PurchaseDetail()
        {
            IsActive = true;
            CreatedDate = DateTime.Now;
        }
    }
}