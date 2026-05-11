using Shared.Pagination;
using System;
using System.Collections.Generic;
using System.Text;

namespace StoreManager.Application.Abstraction.Contracts.Common
{
    public class PagintionQueryParams : PaginationParams
    {
        public string? Search { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }


    }
}
