using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace InventoryManagementWebAPIService.Models.ViewModels
{
    public class MonthlyPurchaseVM
    {
        public string MonthName { get; set; }

        public decimal TotalPurchase { get; set; }
    }

}