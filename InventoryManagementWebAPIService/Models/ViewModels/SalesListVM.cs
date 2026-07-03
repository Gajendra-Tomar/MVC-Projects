using System;

namespace InventoryManagementWebAPIService.Models.ViewModels
{
    public class SalesListVM
    {
        public int SalesId { get; set; }

        public string InvoiceNo { get; set; }

        public DateTime SalesDate { get; set; }

        public string SalesDateString
        {
            get
            {
                return SalesDate.ToString("dd-MM-yyyy");
            }
        }

        public string CustomerName { get; set; }

        public decimal GrandTotal { get; set; }
    }
}