using System;
using System.Collections.Generic;
using System.Text;

namespace StoreManager.Application.Abstraction.Services
{
    public interface ICurrentUserService
    {
        string? Username { get; }
    }
}
