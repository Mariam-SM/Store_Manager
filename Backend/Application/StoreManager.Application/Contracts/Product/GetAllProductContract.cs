using StoreManager.Application.Common.Pagination;
using System;
using System.Collections.Generic;
using System.Text;

namespace StoreManager.Application.Contracts.Product
{
    public class GetAllProductContract : PaginationParams
    {
        public Guid? Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public int? Status { get; set; }
        public decimal? Price { get; set; }
        public int? Quantity { get; set; }
    }
}
