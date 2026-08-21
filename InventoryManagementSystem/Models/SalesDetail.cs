using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InventoryManagementSystem.Models
{
    [Table("SalesDetails")]
    public class SalesDetails
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int SalesDetailId { get; set; }

        [Required]
        public int SalesId { get; set; }

        [Required]
        public int ProductId { get; set; }

        [Required]
        public int Qty { get; set; }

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


        // Sales
        [ForeignKey("SalesId")]
        public virtual Sales Sale { get; set; }

        // Product
        [ForeignKey("ProductId")]
        public virtual Product Product { get; set; }

        // Company
        [ForeignKey("CompanyId")]
        public virtual Company Company { get; set; }


        public SalesDetails()
        {
            IsActive = true;
            CreatedDate = DateTime.Now;
        }
    }
}