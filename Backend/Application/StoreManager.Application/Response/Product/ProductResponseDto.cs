using Shared.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace StoreManager.Application.Response.Product
{
    public class ProductResponseDto
    {
        public Guid ProductId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public ProductStatus Status { get; set; }

        public DateTime CreatedAt { get; set; }
        public string CreatedBy { get; set; }= string.Empty;
        public DateTime UpdatedAt { get; set; }
        public string UpdatedBy { get; set; }= string.Empty;
        public bool IsDeleted { get; set; }

    }
}
