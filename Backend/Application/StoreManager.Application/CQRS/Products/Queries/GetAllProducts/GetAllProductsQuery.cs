using MediatR;
using Shared.Enums;
using StoreManager.Application.Common.Pagination;
using StoreManager.Application.Common.Results;
using StoreManager.Application.Contracts.Product;
using StoreManager.Application.Response.Product;
using System;
using System.Collections.Generic;
using System.Text;

namespace StoreManager.Application.CQRS.Products.Queries.GetAllProducts
{
    public record GetAllProductsQuery(GetAllProductContract Contract ) 
        : IRequest<Result<PaginationResult<ProductResponseDto>>>
    {
      
    }
}
