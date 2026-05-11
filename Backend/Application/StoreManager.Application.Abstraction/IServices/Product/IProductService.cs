using Shared.ApiResponse;
using Shared.Enums;
using Shared.Pagination;
using StoreManager.Application.Abstraction.Contracts.Product;
using StoreManager.Application.Abstraction.DTOs.Response;
using System;
using System.Collections.Generic;
using System.Text;

namespace StoreManager.Application.Abstraction.Services.Product
{
    public interface IProductService
    {
        Task<ProductResponseDto> CreateProductAsync(CreateProductRequestContract productDto);

        Task<PaginationResult<ProductResponseDto>> GetAllProductsAsync(GetProductQueryContract queryContract);

        Task<ProductResponseDto?> GetProductByIdAsync(Guid productId);

        Task<bool> DeleteProductAsync(Guid productId);


        Task<ApiResponse<bool>> UpdateProductStatusAsync(Guid productId, Status newStatus);



    }
}
