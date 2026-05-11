using System;
using System.Collections.Generic;
using System.Text;

namespace StoreManager.Domain.Entities
{
    public class UsersWithRoles
    {
        public string Id { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public string? RoleNames { get; set; }
    }
}
