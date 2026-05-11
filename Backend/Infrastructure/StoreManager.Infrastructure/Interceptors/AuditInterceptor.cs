using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;
using StoreManager.Application.Common;
using StoreManager.Domain.Models.Common;

namespace StoreManager.Infrastructure.Interceptors
{
    public class AuditInterceptor
        (ICurrentUserService currentUser)
        : SaveChangesInterceptor
    {
        public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
            DbContextEventData eventData,
            InterceptionResult<int> result,
            CancellationToken cancellationToken = default)
        {
            var context = eventData.Context;
            if (context == null)
                return new ValueTask<InterceptionResult<int>>(result);

            var entries = context.ChangeTracker.Entries().ToList();

            var now = DateTime.UtcNow;
            var user = currentUser.Username;

            foreach (var entry in entries)
            {
                HandleAudit(entry, now, user);
            }

            return base.SavingChangesAsync(eventData, result, cancellationToken);
        }

        private void HandleAudit(EntityEntry entry, DateTime now, string? user)
        {
            if (entry.Entity is SoftDeleteEntity && entry.State == EntityState.Deleted)
            {
                entry.State = EntityState.Modified;
                entry.Property(nameof(SoftDeleteEntity.IsDeleted)).CurrentValue = true;
                entry.Property(nameof(SoftDeleteEntity.DeletedAt)).CurrentValue = now;
                //entry.Property(nameof(AuditableEntity.UpdatedAt)).CurrentValue = now;
                //entry.Property(nameof(AuditableEntity.UpdatedBy)).CurrentValue = user;
                return;
            }

            if (entry.Entity is AuditableEntity)
            {
                if (entry.State == EntityState.Added)
                {
                    entry.Property(nameof(AuditableEntity.CreatedAt)).CurrentValue = now;
                    //entry.Property(nameof(AuditableEntity.UpdatedAt)).CurrentValue = now;
                    entry.Property(nameof(AuditableEntity.CreatedBy)).CurrentValue = user;
                    //entry.Property(nameof(AuditableEntity.UpdatedBy)).CurrentValue = user;
                }

                if (entry.State == EntityState.Modified)
                {
                    entry.Property(nameof(AuditableEntity.UpdatedAt)).CurrentValue = now;
                    entry.Property(nameof(AuditableEntity.UpdatedBy)).CurrentValue = user;
                }
            }
        }
    }
}