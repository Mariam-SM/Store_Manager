using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace StoreManager.Application.Contracts.Auth
{
    public class LoginContract
    {

        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;

    }
}
