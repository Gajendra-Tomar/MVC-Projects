using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InventoryManagementWebAPIService.Models
{
    [Table("SalesDetails")]
    public class SalesDetail
    {
        [Key]
        public int SalesDetailId { get; set; }

        public int SalesId { get; set; }

        public int ProductId { get; set; }

        public int Qty { get; set; }

        public decimal Rate { get; set; }

        public decimal Amount { get; set; }
    }
}