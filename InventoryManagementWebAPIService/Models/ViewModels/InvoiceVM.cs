using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace InventoryManagementWebAPIService.Models.ViewModels
{
    public class InvoiceVM
    {
        public int SalesId { get; set; }

        public string InvoiceNo { get; set; }

        public DateTime SalesDate { get; set; }

        public string CustomerName { get; set; }

        public string MobileNo { get; set; }

        public string Address { get; set; }

        public decimal GrandTotal { get; set; }

        public List<InvoiceDetailVM> InvoiceDetails { get; set; }
    }


    public class InvoiceDetailVM
    {
        public string ProductName { get; set; }

        public decimal Qty { get; set; }

        public decimal Rate { get; set; }

        public decimal Amount { get; set; }
    }

}
