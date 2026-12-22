using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InventoryManagementSystem.Models
{
    [Table("Categories")]
    public class Category
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int CategoryId { get; set; }

        [Required]
        [StringLength(100)]
        public string CategoryName { get; set; }

        [StringLength(500)]
        public string Description { get; set; }

        [Required]
        public Guid CompanyId { get; set; }

        [Required]
        public DateTime CreatedDate { get; set; }

        public Guid? CreatedBy { get; set; }

        public DateTime? ModifiedDate { get; set; }

        public Guid? ModifiedBy { get; set; }

        [Required]
        public bool IsActive { get; set; }


        // Company
        [ForeignKey("CompanyId")]
        public virtual Company Company { get; set; }

        // Products
        public virtual ICollection<Product> Products { get; set; }


        public Category()
        {
            Products = new HashSet<Product>();
            IsActive = true;
            CreatedDate = DateTime.Now;
        }
    }
}