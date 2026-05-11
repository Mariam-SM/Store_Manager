using System;
using System.Collections.Generic;
using System.Text;

namespace StoreManager.Application.Common.Exceptions
{
   public class NotFoundException(string message) : Exception(message);
}
