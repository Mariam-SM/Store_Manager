using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using StoreManager.Application;
using StoreManager.Domain.Entities;
using StoreManager.Domain.Models;
using StoreManager.Domain.Models.Common;
using System;
using System.Linq.Expressions;


namespace StoreManager.Infrastructure.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>, IApplicationDbContext
    {
        // DbSet for each entities 
        public DbSet<Product> Products{ get; set; }
        public DbSet<ProductStatusHistory> ProductStatusHistories { get; set; }

        //public DbSet<UsersWithRoles> UsersWithRoles { get; set; }
        public DbSet<UsersWithRoles> UsersWithRoles { get; set; }

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
       : base(options)
        {
        }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //modelBuilder.ApplyConfigurationsFromAssembly(typeof(AssemblyInformation).Assembly);

            ApplySoftDeleteQueryFilter(modelBuilder);

            modelBuilder.Entity<UsersWithRoles>()
            .HasNoKey()
            .ToView("vw_UsersWithRoles");
            

            base.OnModelCreating(modelBuilder);
        }

        private void ApplySoftDeleteQueryFilter(ModelBuilder modelBuilder)
        {
            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                var clrType = entityType.ClrType;

                // check if the entity type implements SoftDeleteEntity
                if (typeof(SoftDeleteEntity).IsAssignableFrom(clrType))
                {
                    // parameter => e
                    var parameter = Expression.Parameter(clrType, "e");

                    // e.IsDeleted
                    var property = Expression.Property(parameter, nameof(SoftDeleteEntity.IsDeleted));

                    // !e.IsDeleted
                    var condition = Expression.Equal(property, Expression.Constant(false));

                    // e => !e.IsDeleted
                    var lambda = Expression.Lambda(condition, parameter);

                    modelBuilder.Entity(clrType).HasQueryFilter(lambda);
                }
            }
        }
    }
}
