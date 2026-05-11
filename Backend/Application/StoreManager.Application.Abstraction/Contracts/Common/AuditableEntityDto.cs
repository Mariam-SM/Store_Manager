using System;
using System.Collections.Generic;
using System.Text;

namespace StoreManager.Application.Abstraction.Contracts.Common
{
    public class AuditableEntityDto : BaseEntityDto
    {
        public DateTime CreatedAt { get; set; } 
        public string? CreatedBy { get; set; }
        public DateTime UpdatedAt { get; set; }
        public string? UpdatedBy { get; set; }

    }
}
