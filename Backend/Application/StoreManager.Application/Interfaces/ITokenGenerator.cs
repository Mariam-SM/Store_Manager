using StoreManager.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Text;

namespace StoreManager.Application.Interfaces
{
    public interface ITokenGenerator
    {
        Task<(string token, DateTime expiresAt)> GenerateTokenAsync(
             ApplicationUser user,
             IList<string> roles,
             List<Claim> claimsFromHandler);
    }
}
