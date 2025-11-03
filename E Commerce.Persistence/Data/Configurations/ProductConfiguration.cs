using E_Commerce.Domian.Entities;
using E_Commerce.Domian.Entities.ProductModule;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Persistence.Data.Configurations
{
    internal class ProductConfiguration : IEntityTypeConfiguration<Product>
    {
      

        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.Property(P=>P.Name)
                .HasMaxLength(100);
            builder.Property(P=>P.Description)
                .HasMaxLength(500);
            builder.Property(P=>P.PictureUrl)
                .HasMaxLength(200);
            builder.Property(P=>P.Price)
                .HasPrecision(18,2);
            #region relationships Product-Brand
            builder.HasOne(P => P.ProductBrands)
             .WithMany()
             .HasForeignKey(P => P.BrandId);
            #endregion
            #region Relationship Product-Type
            builder.HasOne(P => P.ProductType)
                .WithMany()
                .HasForeignKey(P => P.TypeId);
            #endregion

        }
    }
}
