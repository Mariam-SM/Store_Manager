using MediatR;
using Shared.Enums;
using StoreManager.Application.Common.Pagination;
using StoreManager.Application.Common.Results;
using StoreManager.Application.Response.Product;
using System;
using System.Collections.Generic;
using System.Text;

namespace StoreManager.Application.CQRS.ProductStatusHistories.Queries.GetAllProductStatusHistories
{
    public record GetProductStatusHistoriesQuery
        (
            Guid? ProductId,
            string? ProductName,
            ProductStatus? OldStatus,
            ProductStatus? NewStatus,
            DateTime? FromDate,
            DateTime? ToDate

        ) : IRequest<Result<PaginationResult<ProductStatusHistoryResponseDto>>>
    {
        public int PageIndex { get; init; } = 1;
        public int PageSize { get; init; } = 10;
    }
}
