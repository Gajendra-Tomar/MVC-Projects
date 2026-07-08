using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace InventoryManagementWebAPIService.Models.ViewModels
{
    public class PurchaseListVM
    {
        public int PurchaseId { get; set; }

        public string InvoiceNo { get; set; }

        public string SupplierName { get; set; }

        public DateTime PurchaseDate { get; set; }

        public decimal GrandTotal { get; set; }

        public int SupplierId { get; set; }

    }

}