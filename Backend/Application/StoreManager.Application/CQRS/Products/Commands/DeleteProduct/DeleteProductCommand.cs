using MediatR;
using StoreManager.Application.Common.Results;
using System;
using System.Collections.Generic;
using System.Text;

namespace StoreManager.Application.CQRS.Products.Commands.DeleteProduct
{
    public record DeleteProductCommand(Guid Id) : IRequest<Result<bool>>
    {
    }
}
