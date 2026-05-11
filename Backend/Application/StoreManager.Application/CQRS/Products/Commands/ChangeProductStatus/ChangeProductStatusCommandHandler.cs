using AutoMapper;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using StoreManager.Application.Common.Results;
using Shared.Enums;

using System;
using System.Collections.Generic;
using System.Text;
using StoreManager.Application.Common.Exceptions;

namespace StoreManager.Application.CQRS.Products.Commands.ChangeProductStatus
{
    public class ChangeProductStatusCommandHandler (IApplicationDbContext context)
        : IRequestHandler<ChangeProductStatusCommand, Result<bool>>
    {
        public async Task<Result<bool>> Handle(ChangeProductStatusCommand request, CancellationToken cancellationToken)
        {
            var productId = request.ProductId;
            var product = await context.Products
                .FirstOrDefaultAsync(p => p.Id == productId, cancellationToken);

            if (product == null)
                return Result<bool>.Failure($"Product with ID {productId} not found.", 404);

            if (product.IsDeleted)
                return Result<bool>.Failure($"Product with ID {productId} is deleted.", 400);

            if (product.Status == request.NewStatus)
                return Result<bool>.Failure($"Product with ID {productId} already has status {request.NewStatus}.", 400);

            product.UpdateStatus(request.NewStatus);

            await context.SaveChangesAsync(cancellationToken);
            return Result<bool>.Success(true);

        }
    }
}
