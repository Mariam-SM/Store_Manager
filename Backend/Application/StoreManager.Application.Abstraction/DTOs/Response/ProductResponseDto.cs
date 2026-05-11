using Shared.Enums;
using StoreManager.Application.Abstraction.Contracts.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace StoreManager.Application.Abstraction.DTOs.Response
{
    public class ProductResponseDto : SoftDeleteEntityDto
    {
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public Status Status { get; set; }

        //public Status OldStatus { get; set; }
        //public Status NewStatus { get; set; }
    }
}
