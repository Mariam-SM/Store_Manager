using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using StoreManager.Application.Common.Exceptions;
using StoreManager.Application.Common.Results;
using System;
using System.Collections.Generic;
using System.Text;

namespace StoreManager.Application.CQRS.Products.Commands.DeleteProduct
{
    public class DeleteProductCommandHandler (IApplicationDbContext context)
        : IRequestHandler<DeleteProductCommand, Result<bool>>
    {
        public async Task<Result<bool>> Handle(DeleteProductCommand request, CancellationToken cancellationToken)
        {
            var productId = request.Id;
            var product = await context.Products
                .FirstOrDefaultAsync(p => p.Id == productId, cancellationToken);

            if (product == null)
                return Result<bool>.Failure($"Product with ID {productId} not found.", 404);

            context.Products.Remove(product);
            await context.SaveChangesAsync(cancellationToken);

            return Result<bool>.Success(true, "Product deleted successfully");
        }
    }
}
