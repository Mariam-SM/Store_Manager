using System;
using System.Collections.Generic;
using System.Text;

namespace StoreManager.Application.Common.Exceptions
{
    public class ForbiddenException(string message) : Exception(message) { }
}
