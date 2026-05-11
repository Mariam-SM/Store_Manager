using Shared.Enums;
using Shared.Pagination;
using System;
using System.Collections.Generic;
using System.Text;

namespace StoreManager.Application.Abstraction.Contracts.Product
{
    public class GetProductStatusHistoryQueryContract : PaginationParams
    {
        public Guid? ProductId { get; set; }
        public string? ProductName { get; set; }
        public Status? OldStatus { get; set; }
        public Status? NewStatus { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
    }
}
