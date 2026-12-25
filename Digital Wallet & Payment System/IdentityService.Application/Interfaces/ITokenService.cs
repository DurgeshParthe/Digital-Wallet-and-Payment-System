using IdentityService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace IdentityService.Application.Interfaces
{
    public interface ITokenService
    {
        (String Token, DateTime ExpireAt) GenerateToken(User user);
    }
}
