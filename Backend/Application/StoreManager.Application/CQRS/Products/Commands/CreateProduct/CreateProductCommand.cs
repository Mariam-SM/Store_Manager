using MediatR;
using StoreManager.Application.Common.Results;
using StoreManager.Application.Response.Product;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace StoreManager.Application.CQRS.Products.Commands.CreateProduct
{
    public record CreateProductCommand
        (
            string Name,
            string? Description,
            decimal Price,
            int Quantity
        ) : IRequest<Result<ProductResponseDto>>
    {
    
    }
}
