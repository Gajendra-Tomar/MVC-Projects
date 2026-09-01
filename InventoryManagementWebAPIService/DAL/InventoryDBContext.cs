using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using InventoryManagementWebAPIService.Models;

namespace InventoryManagementWebAPIService.DAL
{
    public class InventoryDBContext : DbContext
    {
        public InventoryDBContext()
            : base("InventoryDBContext")
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }

        public DbSet<Supplier> Suppliers { get; set; }

        public DbSet<Customer> Customers { get; set; }

        public DbSet<Purchase> Purchases { get; set; }

        public DbSet<PurchaseDetail> PurchaseDetails { get; set; }
        public DbSet<Sales> Sales { get; set; }
        public DbSet<SalesDetail> SalesDetails { get; set; }

        public DbSet<RolesMaster> RolesMasters { get; set; }
        public DbSet<CompanyRolesMapping> CompanyRolesMappings { get; set; }


        public DbSet<MenusMaster> MenusMasters { get; set; }

        public DbSet<RoleMenuPermission> RoleMenuPermissions { get; set; }

        public DbSet<Company> Companies { get; set; }

        public DbSet<ErrorLog> ErrorLogs { get; set; }

    }
}