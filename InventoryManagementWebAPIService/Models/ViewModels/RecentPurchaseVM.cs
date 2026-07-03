using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace InventoryManagementWebAPIService.Models.ViewModels
{
    public class RecentPurchaseVM
    {
        public int PurchaseId { get; set; }

        public string InvoiceNo { get; set; }

        public string SupplierName { get; set; }

        public decimal GrandTotal { get; set; }

        public DateTime PurchaseDate { get; set; }

        public string PurchaseDateString
        {
            get
            {
                return PurchaseDate.ToString("dd-MM-yyyy");
            }
        }
    }


}