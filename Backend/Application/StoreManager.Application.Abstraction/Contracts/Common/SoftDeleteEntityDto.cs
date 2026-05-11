using System;
using System.Collections.Generic;
using System.Text;

namespace StoreManager.Application.Abstraction.Contracts.Common
{
    public class SoftDeleteEntityDto : AuditableEntityDto
    {
        public bool IsDeleted { get; set; } = false;
        public DateTime? DeletedAt { get; set; }

    }
}
