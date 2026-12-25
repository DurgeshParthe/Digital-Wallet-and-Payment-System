using IdentityService.Application.Interfaces;
using IdentityService.Domain.Entities;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace IdentityService.Infrastructure.Authentication
{
    public class TokenService : ITokenService
    {

        private readonly JwtSettings _jwtSettings;

        public TokenService(JwtSettings jwtSettings)
        {
            _jwtSettings = jwtSettings;
        }
        public (string Token, DateTime ExpireAt) GenerateToken(User user)
        {
            var now = DateTime.Now;

            var expiresAt = now.AddMinutes(_jwtSettings.ExpiryInMinutes);

            var claims = new List<Claim>
            {
                new Claim(
                    JwtRegisteredClaimNames.Sub, user.Id.ToString()
                    ),

                new Claim(
                    JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()
                    ),

                new Claim(
                    JwtRegisteredClaimNames.Iat,new DateTimeOffset(now)
                        .ToUnixTimeSeconds().ToString(),
                    ClaimValueTypes.Integer64)                   
                    
            };

            var key = new SymmetricSecurityKey(Convert.FromBase64String(_jwtSettings.SigningKey));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _jwtSettings.Issuer,
                audience: _jwtSettings.Audience,
                claims: claims,
                notBefore: now,
                expires: expiresAt,
                signingCredentials: credentials

            );

            var accessToken = new JwtSecurityTokenHandler().WriteToken(token);

            return (accessToken, expiresAt);
        }
    }
}
