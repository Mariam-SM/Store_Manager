using Shared.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace StoreManager.Application.Response.Product
{
    public class ProductStatusHistoryResponseDto
    {
        public Guid ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public ProductStatus OldStatus { get; set; }
        public ProductStatus NewStatus { get; set; }
        public DateTime CreatedAt { get; set; }
        public string CreatedBy { get; set; } = string.Empty;
        public DateTime UpdatedAt { get; set; }
        public string UpdatedBy { get; set; } = string.Empty;

    }
}
