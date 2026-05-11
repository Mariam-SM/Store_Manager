using Shared.Enums;
using StoreManager.Domain.Models.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace StoreManager.Domain.Models;

public class ProductStatusHistory : AuditableEntity
{
    public Guid ProductId { get; private set; }
    public Product Product { get; private set; } = null!;
    public ProductStatus OldStatus { get; private set; }
    public ProductStatus NewStatus { get; private set; }

    //private ProductStatusHistory() { } // EF --->  ask Eng. 

    public ProductStatusHistory(Guid productId, ProductStatus oldStatus, ProductStatus newStatus)
    {
        ProductId = productId;
        OldStatus = oldStatus;
        NewStatus = newStatus;
    }

}
