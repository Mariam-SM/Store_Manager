using Shared.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace StoreManager.Application.Contracts.Product
{
    public record ChangeProductStatusContract(ProductStatus NewStatus)
    {

    }
}
