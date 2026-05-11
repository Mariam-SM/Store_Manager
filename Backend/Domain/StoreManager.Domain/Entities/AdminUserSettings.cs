using System;
using System.Collections.Generic;
using System.Text;

namespace StoreManager.Domain.Entities
{
    public class AdminUserSettings
    {
        public string FullName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Password { get; set; } = null!;
        public string Role { get; set; } = null!;
    }
}
