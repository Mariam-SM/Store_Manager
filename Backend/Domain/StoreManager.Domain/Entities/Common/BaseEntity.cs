using System;
using System.Collections.Generic;
using System.Text;

namespace StoreManager.Domain.Models.Common
{
    public class BaseEntity
    {
        public Guid Id { get; private set; }
    }
}
