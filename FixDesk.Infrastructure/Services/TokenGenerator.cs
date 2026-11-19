using FixDesk.Application.Common.DTOs;
using FixDesk.Application.Common.Interfaces;
using FixDesk.Infrastructure.Authentication;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace FixDesk.Infrastructure.Services
{
    /// <summary>
    /// JWT issuer over the configured symmetric key. Claims carried:
    /// sub, jti, userId (+ the standard nameidentifier) and one Role claim per
    /// assigned role — no more active-branch/brand claims; tenancy is resolved
    /// per request, not baked into the token.
    /// </summary>
    public class TokenGenerator : ITokenGenerator
    {
        private readonly JwtOptions _jwtOptions;

        public TokenGenerator(IOptions<JwtOptions> options)
        {
            _jwtOptions = options.Value;
        }

        public (string, DateTime) GenerateToken(TokenRequestModel userDetails)
        {
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtOptions.SecretKey));
            var signingCredentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var claims = new List<Claim>
            {
                new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new(ClaimNames.UserId, userDetails.UserId.ToString()),
                new(ClaimTypes.NameIdentifier, userDetails.UserId.ToString()),
                new(ClaimTypes.Role, userDetails.UserRole),
            };

            var expiresFromNow = DateTime.UtcNow.AddHours(_jwtOptions.DurationInHours);

            var token = new JwtSecurityToken(
                issuer: _jwtOptions.Issuer,
                audience: _jwtOptions.Audience,
                claims: claims,
                expires: expiresFromNow,
                signingCredentials: signingCredentials
            );

            return (new JwtSecurityTokenHandler().WriteToken(token), expiresFromNow);
        }
    }

}
