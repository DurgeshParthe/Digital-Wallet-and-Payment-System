using System;
using System.Collections.Generic;
using System.Text;

namespace IdentityService.Application.DTO.Auth
{
    public class LoginResponseDto
    {
        public bool IsSuccess { get; set; }

        public string Message { get; set; } = "Invalid credentials";

        public string? AccessToken { get; set; }

        public DateTime? ExpireAt { get; set; }
    }
}
