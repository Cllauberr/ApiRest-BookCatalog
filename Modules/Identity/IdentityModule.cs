using System.Globalization;
using System.Security.Claims;
using System.Threading.RateLimiting;
using api_rest.Modules.Authorization;
using api_rest.Modules.Identity.Domain;
using api_rest.Testalume.Persistence;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace api_rest.Modules.Identity;

public static class CurrentUser
{
    private const string MfaClaim = "testalume:mfa";

    public static Guid Id(this ClaimsPrincipal principal) => Guid.Parse(principal.FindFirstValue("sub")!);

    public static Guid SessionId(this ClaimsPrincipal principal) => Guid.Parse(principal.FindFirstValue("sid")!);

    public static bool MfaSatisfied(this ClaimsPrincipal principal) => principal.HasClaim(MfaClaim, "true");

    public static Actor Actor(this ClaimsPrincipal principal) => new(principal.Id(), principal.MfaSatisfied());

    // O token só é aceito enquanto a sessão correspondente continuar válida.
    internal static async Task ValidateSessionAsync(TokenValidatedContext context)
    {
        var principal = context.Principal!;
        if (!Guid.TryParse(principal.FindFirstValue("sid"), out var sessionId))
        {
            context.Fail("Missing session.");
            return;
        }

        var db = context.HttpContext.RequestServices.GetRequiredService<TestalumeDbContext>();
        var now = context.HttpContext.RequestServices.GetRequiredService<TimeProvider>().GetUtcNow();
        var userId = principal.Id();
        var session = await db.AuthSessions.AsNoTracking()
            .Where(s => s.Id == sessionId && s.UserId == userId && s.RevokedAt == null && s.ExpiresAt > now)
            .Where(s => db.Users.Any(u => u.Id == s.UserId && u.SecurityStamp == s.SecurityStamp))
            .SingleOrDefaultAsync(context.HttpContext.RequestAborted);
        if (session is null)
        {
            context.Fail("Session is no longer valid.");
        }
        else if (session.MfaSatisfied)
        {
            ((ClaimsIdentity)principal.Identity!).AddClaim(new Claim(MfaClaim, "true"));
        }
    }
}

public static class IdentityModule
{
    public const string AuthenticationScheme = "TestalumeBearer";

    public static IServiceCollection AddIdentityModule(
        this IServiceCollection services, IConfiguration configuration, IHostEnvironment environment)
    {
        if (!environment.IsDevelopment())
        {
            throw new InvalidOperationException("No e-mail provider is configured outside Development.");
        }

        var jwt = new JwtSettings(configuration.GetSection("Testalume:Jwt"));
        services.AddSingleton(jwt);
        services.AddSingleton(TimeProvider.System);
        services.AddSingleton<IAccountEmailSender, FileAccountEmailSender>();
        services.AddDataProtection().SetApplicationName("Testalume");

        services.AddIdentityCore<AppUser>(options =>
            {
                options.User.RequireUniqueEmail = true;
                options.Password.RequiredLength = 12;
                options.Password.RequireDigit = false;
                options.Password.RequireLowercase = false;
                options.Password.RequireUppercase = false;
                options.Password.RequireNonAlphanumeric = false;
                options.Lockout.MaxFailedAccessAttempts = 5;
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
            })
            .AddEntityFrameworkStores<TestalumeDbContext>()
            .AddUserStore<ProtectedUserStore>()
            .AddDefaultTokenProviders();
        services.Configure<DataProtectionTokenProviderOptions>(options => options.TokenLifespan = TimeSpan.FromHours(1));

        services.AddScoped<TokenService>();
        services.AddScoped<AccountService>();
        services.AddScoped<SignInService>();

        services.AddAuthentication()
            .AddJwtBearer(AuthenticationScheme, options =>
            {
                options.MapInboundClaims = false;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    ClockSkew = TimeSpan.Zero,
                    ValidIssuer = jwt.Issuer,
                    ValidAudience = jwt.Audience,
                    IssuerSigningKey = jwt.Key,
                    ValidAlgorithms = [SecurityAlgorithms.HmacSha256]
                };
                options.Events = new JwtBearerEvents { OnTokenValidated = CurrentUser.ValidateSessionAsync };
            });
        services.AddAuthorization();
        services.AddRateLimiter(ConfigureRateLimiter);

        return services;
    }

    private static void ConfigureRateLimiter(RateLimiterOptions options)
    {
        options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
        options.OnRejected = (context, _) =>
        {
            if (context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter))
            {
                context.HttpContext.Response.Headers.RetryAfter =
                    ((int)retryAfter.TotalSeconds).ToString(CultureInfo.InvariantCulture);
            }

            return ValueTask.CompletedTask;
        };
        // Atrás do BFF todas as chamadas partem do mesmo IP; revisar antes do staging.
        options.AddPolicy(IdentityController.RateLimitPolicy, context =>
        {
            var limit = context.RequestServices.GetRequiredService<IConfiguration>()
                .GetValue("RateLimiting:IdentityPerMinute", 20);
            return RateLimitPartition.GetFixedWindowLimiter(
                context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                _ => new FixedWindowRateLimiterOptions { PermitLimit = limit, Window = TimeSpan.FromMinutes(1) });
        });
    }
}
