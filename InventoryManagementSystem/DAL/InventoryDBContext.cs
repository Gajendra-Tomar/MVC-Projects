using InventoryManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;

namespace InventoryManagementSystem.DAL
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

        public DbSet<OTPCode> OTPCodes { get; set; }
        public DbSet<PasswordHistory> PasswordHistorys { get; set; }

        public DbSet<Role> Roles { get; set; }



    }
}
