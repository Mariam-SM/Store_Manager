using System;
using System.Collections.Generic;
using System.Text;

namespace StoreManager.Domain.Models.Common
{
    public class SoftDeleteEntity : AuditableEntity
    {
        public bool IsDeleted { get; set; } = false;
        public DateTime? DeletedAt { get; private set; }

    }
}
