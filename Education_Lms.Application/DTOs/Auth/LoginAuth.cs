using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Education_Lms.Application.DTOs.Auth
{

    public class LoginRequest
    {
        public string EmailID { get; set; } = string.Empty;

        public string Password { get; set; } = string.Empty;
    }
    public class LoginResponse
    {
        public string Message { get; set; } = string.Empty;

        public string AccessToken { get; set; } = string.Empty;

        public DateTime ExpiresAt { get; set; }

        public string Role { get; set; } = string.Empty;
    }
}
