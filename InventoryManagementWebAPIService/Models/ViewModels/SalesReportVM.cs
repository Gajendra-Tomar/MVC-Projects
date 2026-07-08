using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace InventoryManagementWebAPIService.Models.ViewModels
{
    public class SalesReportVM
    {
        public int SalesId { get; set; }

        public string InvoiceNo { get; set; }

        public int CustomerId { get; set; }

        public string CustomerName { get; set; }

        public DateTime SalesDate { get; set; }

        public decimal GrandTotal { get; set; }
    }

}
