using System;
using System.Collections.Generic;
using System.Text;

namespace StoreManager.Application.Common
{
    public interface ICurrentUserService
    {
        string? Username { get; }
    }
}
