using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using StoreManager.Application.Common.Exceptions;
using StoreManager.Application.Common.Results;
using StoreManager.Application.Response.Product;


namespace StoreManager.Application.CQRS.Products.Queries.GetProductById
{
    public class GetProductByIdQueryHandler(IApplicationDbContext context, IMapper mapper)
        : IRequestHandler<GetProductByIdQuery, Result<ProductResponseDto>>
    {
        public async Task<Result<ProductResponseDto>> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
        {
            var productId = request.Id;

            var product = await context.Products.FirstOrDefaultAsync(p => p.Id == productId, cancellationToken);

            if (product is null)
                return Result<ProductResponseDto>.Failure($"Product with ID {productId} not found.", 404);

            var productMapped = mapper.Map<ProductResponseDto>(product);
            return Result<ProductResponseDto>.Success(productMapped, "Product retrieved successfully");
        }
    }
}
