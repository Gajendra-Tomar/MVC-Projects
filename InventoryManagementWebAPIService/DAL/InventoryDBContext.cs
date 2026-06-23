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
    }
}