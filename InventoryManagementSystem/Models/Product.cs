using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace InventoryManagementSystem.Models
{

    [Table("Products")]
    public class Product
    {

            [Key]
            public int ProductId { get; set; }

            public int CategoryId { get; set; }

            public string ProductName { get; set; }

            public string ProductCode { get; set; }

            public decimal PurchasePrice { get; set; }

            public decimal SalePrice { get; set; }

            public int CurrentStock { get; set; }

            public bool IsActive { get; set; }

            public DateTime CreatedDate { get; set; }

            public Guid CompanyId { get; set; }

            //public string CompanyCode { get; set; }

            public Guid? CreatedBy { get; set; }
            public Guid? ModifiedBy { get; set; }
            public DateTime ModifiedDate { get; set; }

    }
}