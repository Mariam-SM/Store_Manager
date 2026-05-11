using StoreManager.Application.Common.Pagination;
using System;
using System.Collections.Generic;
using System.Text;

namespace StoreManager.Application.Contracts.User
{
    public class GetAllUsersContract : PaginationParams
    {
        public string? FullName { get; set; }
        public string? Email { get; set; }
        public string? Role { get; set; }

    }
}
