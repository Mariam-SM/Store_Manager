
using Shared.Enums;
using StoreManager.Domain.Models.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace StoreManager.Domain.Models
{
    public class Product : SoftDeleteEntity
    {
        public string Name { get; private set; } = string.Empty;
        public string? Description { get; private set; } = string.Empty;
        public decimal Price { get; private set; }
        public int Quantity { get; private set; }

        public ProductStatus Status { get; private set; }

        private readonly List<ProductStatusHistory> _statusHistories = new();
        public IReadOnlyCollection<ProductStatusHistory> StatusHistories => _statusHistories;

        public void UpdateStatus(ProductStatus newStatus)
        {
           
            var history = new ProductStatusHistory(
                this.Id,
                Status,
                newStatus
            );

            _statusHistories.Add(history);
            Status = newStatus;

        }
    }
}
