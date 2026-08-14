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

        public Guid CompanyId { get; set; }
        public Guid CreatedBy { get; set; }
        public Guid ModifiedBy { get; set; }
        public DateTime ModifiedDate { get; set; }

    }

    public class PurchaseDetailVM
    {
        public int ProductId { get; set; }

        public decimal Qty { get; set; }

        public decimal Rate { get; set; }

        public decimal Amount { get; set; }

        public Guid CompanyId { get; set; }
        public Guid CreatedBy { get; set; }
        public Guid ModifiedBy { get; set; }
        public DateTime ModifiedDate { get; set; }

    }
}