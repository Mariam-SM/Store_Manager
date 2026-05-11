using MediatR;
using StoreManager.Application.Common.Results;
using StoreManager.Application.Response.Product;
using System;
using System.Collections.Generic;
using System.Text;

namespace StoreManager.Application.CQRS.Products.Queries.GetProductById
{
    public record GetProductByIdQuery (Guid Id): IRequest<Result<ProductResponseDto>>
    {
    }
}
