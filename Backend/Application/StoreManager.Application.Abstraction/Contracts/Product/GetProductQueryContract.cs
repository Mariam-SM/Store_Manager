using Shared.Pagination;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace StoreManager.Application.Abstraction.Contracts.Product
{
    public class GetProductQueryContract : PaginationParams
    {
        public string? Name { get; set; }
        public string? Description { get; set; }

        public decimal? Price { get; set; }

        public int? Quantity { get; set; }

    }
}
