using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace InventoryManagementWebAPIService.Models.ViewModels
{
    public class DashboardVM
    {
        public int TotalProducts { get; set; }

        public int TotalCategories { get; set; }

        public int TotalCustomers { get; set; }

        public int TotalSuppliers { get; set; }

        public decimal TodayPurchase { get; set; }

        public decimal TodaySales { get; set; }

        public int LowStockCount { get; set; }

        public decimal StockValue { get; set; }
    }

}