using System;
using System.Collections.Generic;
using System.Text;

namespace StoreManager.Application.Response.Auth
{
    public class LoginResponse
    {
        // id, fullName, email, role, claims (list of claim strings),
        // token, and expiresAt. The token must be returned in the response body as a plain string.
        public string Id { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public List<string> Roles { get; set; } = new();
        public List<string> Claims { get; set; } = new List<string>();
        public string Token { get; set; } = string.Empty;
        public DateTime ExpiresAt { get; set; }




    }
}
