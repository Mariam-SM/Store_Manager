using Microsoft.EntityFrameworkCore;
using StoreManager.Domain.Entities;
using StoreManager.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace StoreManager.Application
{
    public interface IApplicationDbContext
    {
        DbSet<Product> Products { get; }
        DbSet<ProductStatusHistory> ProductStatusHistories { get; }
        DbSet<UsersWithRoles> UsersWithRoles { get; }

        Task<int> SaveChangesAsync(CancellationToken cancellationToken);
    }
}
