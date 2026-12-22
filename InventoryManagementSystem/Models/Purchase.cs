using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InventoryManagementSystem.Models
{
    [Table("Purchases")]
    public class Purchase
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int PurchaseId { get; set; }

        [Required]
        public int SupplierId { get; set; }

        [StringLength(50)]
        public string InvoiceNo { get; set; }

        [Required]
        public DateTime PurchaseDate { get; set; }

        [Column(TypeName = "decimal")]
        public decimal? GrandTotal { get; set; }

        [StringLength(500)]
        public string Remarks { get; set; }

        [Required]
        public Guid CompanyId { get; set; }

        [Required]
        public DateTime CreatedDate { get; set; }

        public Guid? CreatedBy { get; set; }

        public DateTime? ModifiedDate { get; set; }

        public Guid? ModifiedBy { get; set; }

        [Required]
        public bool IsActive { get; set; }


        // Supplier
        [ForeignKey("SupplierId")]
        public virtual Supplier Supplier { get; set; }

        // Company
        [ForeignKey("CompanyId")]
        public virtual Company Company { get; set; }

        // Purchase Details
        public virtual ICollection<PurchaseDetail> PurchaseDetails { get; set; }


        public Purchase()
        {
            PurchaseDetails = new HashSet<PurchaseDetail>();

            IsActive = true;
            CreatedDate = DateTime.Now;
        }
    }
}