using System;
using System.Collections.Generic;

namespace InventoryManagementWebAPIService.Models.ViewModels
{
    public class PurchaseVM
    {
        public int PurchaseId { get; set; }

        public int SupplierId { get; set; }

        public string InvoiceNo { get; set; }

        public DateTime PurchaseDate { get; set; }

        public decimal GrandTotal { get; set; }

        public string Remarks { get; set; }

        public List<PurchaseDetailVM> PurchaseDetails { get; set; }
    }

    public class PurchaseDetailVM
    {
        public int ProductId { get; set; }

        public decimal Qty { get; set; }

        public decimal Rate { get; set; }

        public decimal Amount { get; set; }
    }
}