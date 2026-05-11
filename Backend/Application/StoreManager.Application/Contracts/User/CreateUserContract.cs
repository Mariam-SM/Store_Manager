using StoreManager.Application.Common.Pagination;
using System;
using System.Collections.Generic;
using System.Text;

namespace StoreManager.Application.Contracts.User
{
    public class CreateUserContract
    {
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string ConfirmPassword { get; set; } = string.Empty;
        public List<string> Roles { get; set; } = new();
    }
}
