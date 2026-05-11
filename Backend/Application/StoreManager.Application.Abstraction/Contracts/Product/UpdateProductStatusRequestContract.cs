using Shared.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace StoreManager.Application.Abstraction.Contracts.Product
{
    public class UpdateProductStatusRequestContract
    {
        public Status NewStatus { get; set; }

    }
}
