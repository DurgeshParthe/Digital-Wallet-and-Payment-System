using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace IdentityService.Application.DTO.Auth
{
    public class LoginRequestDto
    {
        [Required]
        [StringLength(200)]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required] 
        [StringLength(100)]
        public string Password { get; set; }
    }
}
