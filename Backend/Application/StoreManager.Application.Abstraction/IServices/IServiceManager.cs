using StoreManager.Application.Abstraction.Services.Product;
using StoreManager.Application.Abstraction.Services.ProductStatusHistories;
using System;
using System.Collections.Generic;
using System.Text;

namespace StoreManager.Application.Abstraction.Services
{
    public interface IServiceManager
    {
        public IProductService ProductService { get; }
        public IProductStatusHistoryService ProductStatusHistoryService { get; }
    }
}
