using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StoreManager.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace StoreManager.Infrastructure.Data.Config.ProductStatusHistoriesConfigurations
{
    public class ProductStatusHistoryConfigurations : IEntityTypeConfiguration<ProductStatusHistory>
    {
        public void Configure(EntityTypeBuilder<ProductStatusHistory> builder)
        {

             builder.Property(p => p.OldStatus)
                .IsRequired();


            builder.HasOne(p => p.Product)
                .WithMany(p => p.StatusHistories)
                .HasForeignKey(p => p.ProductId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
