using MediatR;
using Shared.Enums;
using StoreManager.Application.Common.Results;


namespace StoreManager.Application.CQRS.Products.Commands.ChangeProductStatus
{
    public record ChangeProductStatusCommand 
        (
            Guid ProductId,
            ProductStatus NewStatus
        )
        : IRequest<Result<bool>>
    {
    }
}
