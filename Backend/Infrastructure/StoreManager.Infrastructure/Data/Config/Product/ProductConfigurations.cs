using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;
using ProductEntity = StoreManager.Domain.Models.Product;

namespace StoreManager.Infrastructure.Data.Config.Product
{
    public class ProductConfigurations : IEntityTypeConfiguration<ProductEntity>
    {
        public void Configure(EntityTypeBuilder<ProductEntity> builder)
        {
            builder.Property(p => p.Name)
                .HasMaxLength(200)
                .HasColumnType("nvarchar()")
                .IsRequired();

            builder.Property(p => p.Description).HasMaxLength(1000);

            builder.Property(p => p.Price)
                .HasColumnType("decimal(18,2)")
                .IsRequired();

            builder.Property(p => p.Quantity)
                .IsRequired();

            builder.Property(p=>p.CreatedAt).IsRequired();
            builder.Property(p => p.CreatedBy).HasMaxLength(100).IsRequired();


            // Relation between Product and ProductStatusHistory

            builder.HasMany(p => p.StatusHistories)
                    .WithOne()
                    .HasForeignKey("ProductId")
                    .OnDelete(DeleteBehavior.Cascade);

            builder.Metadata
                .FindNavigation(nameof(ProductEntity.StatusHistories))!
                .SetPropertyAccessMode(PropertyAccessMode.Field);
        }
    }
}
