using System;
using System.Collections.Generic;

namespace InventoryManagementWebAPIService.Models.ViewModels
{
    public class SalesVM
    {
        public int SalesId { get; set; }

        public int CustomerId { get; set; }

        public string InvoiceNo { get; set; }

        public DateTime SalesDate { get; set; }

        public decimal GrandTotal { get; set; }

        public string Remarks { get; set; }

        public List<SalesDetailVM> SalesDetails { get; set; }
    }

    public class SalesDetailVM
    {
        public int ProductId { get; set; }

        public int Qty { get; set; }

        public decimal Rate { get; set; }

        public decimal Amount { get; set; }
    }
}