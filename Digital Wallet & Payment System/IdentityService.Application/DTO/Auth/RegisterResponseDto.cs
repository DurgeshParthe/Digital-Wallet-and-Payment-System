using System;
using System.Collections.Generic;
using System.Text;

namespace IdentityService.Application.DTO.Auth
{
    public class RegisterResponseDto
    {
        public bool IsSuccess { get; set; }

        public string Message { get; set; } = string.Empty;

        public Guid? UserId { get; set; }

        public bool IsDuplicate { get; set; } 
    }
}
