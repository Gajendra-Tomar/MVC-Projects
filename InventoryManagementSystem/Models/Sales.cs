using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InventoryManagementSystem.Models
{
    [Table("Sales")]
    public class Sales
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int SalesId { get; set; }

        [Required]
        public int CustomerId { get; set; }

        [Required]
        [StringLength(50)]
        public string InvoiceNo { get; set; }

        [Required]
        public DateTime SalesDate { get; set; }

        [Required]
        [Column(TypeName = "decimal")]
        public decimal GrandTotal { get; set; }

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


        // Customer
        [ForeignKey("CustomerId")]
        public virtual Customer Customer { get; set; }

        // Company
        [ForeignKey("CompanyId")]
        public virtual Company Company { get; set; }

        // Sales Details
        public virtual ICollection<SalesDetails> SalesDetails { get; set; }


        public Sales()
        {
            SalesDetails = new HashSet<SalesDetails>();

            IsActive = true;
            CreatedDate = DateTime.Now;
        }
    }
}