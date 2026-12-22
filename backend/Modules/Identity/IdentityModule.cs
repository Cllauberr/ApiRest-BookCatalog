using System.Text;
using api_rest.Modules.Identity.Application;
using api_rest.Modules.Identity.Domain;
using api_rest.Modules.Identity.Infrastructure;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;

namespace api_rest.Modules.Identity;

public static class IdentityModule
{
    public static IServiceCollection AddIdentityModule(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IUserService, UserService>();

        var securityKeyBytes = Encoding.UTF8.GetBytes(
            configuration["SecurityKey"]
            ?? throw new InvalidOperationException("A JWT signing key is required in SecurityKey."));
        if (securityKeyBytes.Length < 32)
        {
            throw new InvalidOperationException("SecurityKey must contain at least 32 bytes.");
        }

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ClockSkew = TimeSpan.Zero,
                    ValidIssuer = configuration["Issuer"],
                    ValidAudience = configuration["Audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(securityKeyBytes)
                };
            });

        services.AddAuthorization();

        return services;
    }
}
