using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using E_Commerce.Domian.Entities.ProductModule;
using Microsoft.EntityFrameworkCore;
namespace E_Commerce.Persistence.Data
{
    public class StoreDb:DbContext
    {
        public StoreDb(DbContextOptions<StoreDb>options):base()
        {
            
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(StoreDb).Assembly);

        }
        #region DbSet
        public DbSet<Product> Products { get; set; }
        public DbSet<ProductBrand> ProductBrands { get; set; }
        public DbSet<ProductType> ProductTypes { get; set; }

        #endregion
    }
}
