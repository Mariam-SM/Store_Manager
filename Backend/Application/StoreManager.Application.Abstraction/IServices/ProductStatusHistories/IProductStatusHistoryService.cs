using Shared.ApiResponse;
using Shared.Enums;
using Shared.Pagination;
using StoreManager.Application.Abstraction.Contracts.Product;
using StoreManager.Application.Abstraction.DTOs.Response;
using System;
using System.Collections.Generic;
using System.Text;

namespace StoreManager.Application.Abstraction.Services.ProductStatusHistories
{
    public interface IProductStatusHistoryService
    {
        
        Task<PaginationResult<ProductStatusHistoryResponseDto>> GetProductStatusHistoryAsync(GetProductStatusHistoryQueryContract query);

    }
}
