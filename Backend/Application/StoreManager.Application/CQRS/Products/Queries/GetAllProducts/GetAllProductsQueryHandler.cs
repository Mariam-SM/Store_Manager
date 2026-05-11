using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Shared.Enums;
using StoreManager.Application.Common.Pagination;
using StoreManager.Application.Common.Results;
using StoreManager.Application.Response.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace StoreManager.Application.CQRS.Products.Queries.GetAllProducts
{
    public class GetAllProductsQueryHandler : IRequestHandler<GetAllProductsQuery, Result<PaginationResult<ProductResponseDto>>>
    {
        private readonly IApplicationDbContext _context;
        private readonly IMapper _mapper;

        public GetAllProductsQueryHandler(IApplicationDbContext context, IMapper mapper)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        }

        public async Task<Result<PaginationResult<ProductResponseDto>>> Handle(
            GetAllProductsQuery query,
            CancellationToken cancellationToken)
        {
            var productQuery = _context.Products
                .AsNoTracking()
                .AsQueryable();

            if (query.Contract.Id.HasValue)
                productQuery = productQuery.Where(p => p.Id == query.Contract.Id.Value);

            if (!string.IsNullOrWhiteSpace(query.Contract.Name))
                productQuery = productQuery.Where(p => p.Name.Contains(query.Contract.Name));

            if (!string.IsNullOrWhiteSpace(query.Contract.Description))
                productQuery = productQuery.Where(p => p.Description!.Contains(query.Contract.Description));

            if (query.Contract.Status.HasValue)
            {
                // Contract.Status is an int? while Product.Status is an enum (ProductStatus).
                // Cast the int value to the enum type before comparing to avoid CS0019.
                var status = (ProductStatus)query.Contract.Status.Value;
                productQuery = productQuery.Where(p => p.Status == status);
            }

            if (query.Contract.Price.HasValue)
                productQuery = productQuery.Where(p => p.Price == query.Contract.Price.Value);

            if (query.Contract.Quantity.HasValue)
                productQuery = productQuery.Where(p => p.Quantity == query.Contract.Quantity.Value);

            productQuery = productQuery.OrderByDescending(p => p.CreatedAt);

            var totalCount = await productQuery.CountAsync(cancellationToken);

            var products = await productQuery
                .Skip((query.Contract.PageIndex - 1) * query.Contract.PageSize)
                .Take(query.Contract.PageSize)
                .ToListAsync(cancellationToken);

            var productDtos = _mapper.Map<List<ProductResponseDto>>(products);

            var paginated = new PaginationResult<ProductResponseDto>(
                productDtos,
                totalCount,
                query.Contract.PageIndex,
                query.Contract.PageSize
            );

            return Result<PaginationResult<ProductResponseDto>>.Success(paginated);
        }
    }
}
