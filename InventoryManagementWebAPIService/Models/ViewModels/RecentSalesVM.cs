using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace InventoryManagementWebAPIService.Models.ViewModels
{
    public class RecentSalesVM
    {
        public int SalesId { get; set; }

        public string InvoiceNo { get; set; }

        public string CustomerName { get; set; }

        public decimal GrandTotal { get; set; }

        public DateTime SalesDate { get; set; }

        public string SalesDateString
        {
            get
            {
                return SalesDate.ToString("dd-MM-yyyy");
            }
        }
    }


}