using System;
using System.Collections.Generic;
using System.Text;

namespace StoreManager.Application.Common.Pagination
{
    public class PaginationResult<T>
    {
        public IEnumerable<T> Items { get; private set; } = Enumerable.Empty<T>();
        public int TotalCount { get; private set; }
        public int PageIndex { get; private set; }
        public int PageSize { get; private set; }
        public int TotalPages => (int)Math.Ceiling((decimal) TotalCount / PageSize);

        public PaginationResult(IEnumerable<T> items , int totalCount, int pageIndex, int pageSize)
        {
            Items = items;
            TotalCount = totalCount;
            PageIndex = pageIndex;
            PageSize = pageSize;
            
        }
    }
}
