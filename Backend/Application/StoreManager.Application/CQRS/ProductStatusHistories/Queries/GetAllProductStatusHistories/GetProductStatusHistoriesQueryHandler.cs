using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using StoreManager.Application.Common.Pagination;
using StoreManager.Application.Common.Results;
using StoreManager.Application.Response.Product;
using System;
using System.Collections.Generic;
using System.Text;

namespace StoreManager.Application.CQRS.ProductStatusHistories.Queries.GetAllProductStatusHistories
{
    public class GetProductStatusHistoriesQueryHandler
        (IApplicationDbContext context, IMapper mapper)
        : IRequestHandler<GetProductStatusHistoriesQuery, Result<PaginationResult<ProductStatusHistoryResponseDto>>>
    {
        public async Task<Result<PaginationResult<ProductStatusHistoryResponseDto>>> Handle(GetProductStatusHistoriesQuery query, CancellationToken cancellationToken)
        {
            var productStatusHistoryQuery = context.ProductStatusHistories
                .Include(p => p.Product)
                .AsNoTracking()
                .Where(p => !p.Product.IsDeleted)
                .AsQueryable();

            // Filtering (in-memory)
            if (!string.IsNullOrEmpty(query.ProductName))
                productStatusHistoryQuery = productStatusHistoryQuery.Where(p => p.Product.Name.Contains(query.ProductName));
            if (query.ProductId.HasValue)
                productStatusHistoryQuery = productStatusHistoryQuery.Where(p => p.ProductId == query.ProductId.Value);

            if (query.OldStatus.HasValue)
                productStatusHistoryQuery = productStatusHistoryQuery.Where(p => p.OldStatus == query.OldStatus.Value);

            if (query.NewStatus.HasValue)
                productStatusHistoryQuery = productStatusHistoryQuery.Where(p => p.NewStatus == query.NewStatus.Value);

            if (query.FromDate.HasValue)
                productStatusHistoryQuery = productStatusHistoryQuery.Where(p => p.CreatedAt >= query.FromDate.Value.Date);

            if (query.ToDate.HasValue)
                productStatusHistoryQuery = productStatusHistoryQuery.Where(p => p.CreatedAt < query.ToDate.Value.Date.AddDays(1));

            // Sorting
            productStatusHistoryQuery = productStatusHistoryQuery.OrderByDescending(p => p.CreatedAt);

            // Count
            var totalCount = await productStatusHistoryQuery.CountAsync();

            // Pagination
            var pagedHistories = await productStatusHistoryQuery
                .Skip((query.PageIndex - 1) * query.PageSize)
                .Take(query.PageSize)
                .ToListAsync();

            // Mapping
            var mappedHistories = mapper.Map<IEnumerable<ProductStatusHistoryResponseDto>>(pagedHistories);

            var paginatedResult = new PaginationResult<ProductStatusHistoryResponseDto>(
                mappedHistories, totalCount, query.PageIndex, query.PageSize);

            return Result<PaginationResult<ProductStatusHistoryResponseDto>>.Success(paginatedResult);

        }
    
    }
}
