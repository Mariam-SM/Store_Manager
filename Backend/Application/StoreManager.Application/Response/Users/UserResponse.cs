using StoreManager.Application.Common.Pagination;
using System;
using System.Collections.Generic;
using System.Text;

namespace StoreManager.Application.Response.Users
{
    public class UserResponse : PaginationParams
    {
        public string UserId { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public List<string> Roles { get; set; } = new();
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }


    }
}
