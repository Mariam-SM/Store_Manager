using System;
using System.Collections.Generic;
using System.Text;

namespace StoreManager.Application.Common.Exceptions
{
    public class BadRequestException(string message) : Exception(message) { }
}
