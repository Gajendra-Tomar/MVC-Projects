using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace InventoryManagementWebAPIService.Models
{
    [Table("Products")]
    public class Product
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ProductId { get; set; }

        [Required]
        public int CategoryId { get; set; }

        [Required]
        [StringLength(200)]
        public string ProductName { get; set; }

        [StringLength(50)]
        public string ProductCode { get; set; }

        [Column(TypeName = "decimal")]
        public decimal? PurchasePrice { get; set; }

        [Column(TypeName = "decimal")]
        public decimal? SalePrice { get; set; }

        public int? CurrentStock { get; set; }

        [Required]
        public Guid CompanyId { get; set; }

        [Required]
        public DateTime CreatedDate { get; set; }

        public Guid? CreatedBy { get; set; }

        public DateTime? ModifiedDate { get; set; }

        public Guid? ModifiedBy { get; set; }

        [Required]
        public bool IsActive { get; set; }


        // Category
        [ForeignKey("CategoryId")]
        public virtual Category Category { get; set; }

        // Company
        [ForeignKey("CompanyId")]
        public virtual Company Company { get; set; }

        // Purchase Details
        public virtual ICollection<PurchaseDetail> PurchaseDetails { get; set; }

        // Sales Details
        public virtual ICollection<SalesDetail> SalesDetails { get; set; }


        public Product()
        {
            PurchaseDetails = new HashSet<PurchaseDetail>();
            SalesDetails = new HashSet<SalesDetail>();

            CurrentStock = 0;
            IsActive = true;
            CreatedDate = DateTime.Now;
        }
    }

}