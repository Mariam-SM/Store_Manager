using AutoMapper;
using MediatR;
using StoreManager.Application.Common.Results;
using StoreManager.Application.Response.Product;
using StoreManager.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace StoreManager.Application.CQRS.Products.Commands.CreateProduct
{
    public class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, Result<ProductResponseDto>>
    {
        private readonly IApplicationDbContext _context;
        private readonly IMapper _mapper;

        public CreateProductCommandHandler(IApplicationDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }   

        public async Task<Result<ProductResponseDto>> Handle(CreateProductCommand request, CancellationToken cancellationToken)
        {
            var product = _mapper.Map<Product>(request);
            _context.Products.Add(product);
     
            await _context.SaveChangesAsync(cancellationToken);
            var productDto = _mapper.Map<ProductResponseDto>(product);
            return Result<ProductResponseDto>.Success(productDto, "Product created successfully");
        }

    }
}
