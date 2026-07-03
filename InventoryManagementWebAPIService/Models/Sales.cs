using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InventoryManagementWebAPIService.Models
{
    [Table("Sales")]
    public class Sales
    {
        [Key]
        public int SalesId { get; set; }

        public int CustomerId { get; set; }

        public string InvoiceNo { get; set; }

        public DateTime SalesDate { get; set; }

        public decimal GrandTotal { get; set; }

        public string Remarks { get; set; }

        public bool IsActive { get; set; }

        public DateTime CreatedDate { get; set; }
    }
}