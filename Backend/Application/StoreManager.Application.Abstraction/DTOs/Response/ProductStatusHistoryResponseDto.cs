using Shared.Enums;
using StoreManager.Application.Abstraction.Contracts.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace StoreManager.Application.Abstraction.DTOs.Response
{
    public class ProductStatusHistoryResponseDto: AuditableEntityDto
    {
        public string ProductName { get; set; } = string.Empty;
        public Status OldStatus { get; set; }
        public Status NewStatus { get; set; }

    }
}
