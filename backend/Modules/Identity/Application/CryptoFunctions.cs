using System;
using System.Text;
using api_rest.Modules.Identity.Domain;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.Extensions.Configuration;
using System.Security.Claims;

namespace api_rest.Modules.Identity.Application;

public class CryptoFunctions
{
    public static string GenerateToken(IConfiguration configuration, User user)
    {
        var securityKey = configuration["SecurityKey"] ?? throw new InvalidOperationException("SecurityKey not found in configuration");
        var s = Encoding.UTF8.GetBytes(securityKey);
        SymmetricSecurityKey key = new(s);

        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var tokenExpireTimeString = configuration["TokenExpireTimeLapse"] ?? "30";
        int tokenExpireTimeLapse = int.Parse(tokenExpireTimeString);
        var now = DateTime.UtcNow;

        var token = new JwtSecurityToken(
            issuer: configuration["Issuer"],
            audience: configuration["Audience"],
            claims:
            [
                new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.UniqueName, user.Login),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(JwtRegisteredClaimNames.Iat, EpochTime.GetIntDate(now).ToString(), ClaimValueTypes.Integer64)
            ],
            notBefore: now,
            expires: now.AddMinutes(tokenExpireTimeLapse),
            signingCredentials: creds);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
