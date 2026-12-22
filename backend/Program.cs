using api_rest.Infrastructure.Api;
using api_rest.Modules.Authorization;
using api_rest.Modules.Identity;
using api_rest.Modules.Library;
using api_rest.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using Npgsql;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApiConventions();

builder.Services.AddDbContext<AppDbContext>(options =>
{
    var connectionString = builder.Configuration["TESTALUME_DATABASE_CONNECTIONSTRING"]
        ?? builder.Configuration.GetConnectionString("DefaultConnection");

    if (string.IsNullOrWhiteSpace(connectionString))
        throw new InvalidOperationException("A PostgreSQL connection string is required in TESTALUME_DATABASE_CONNECTIONSTRING.");

    var postgresConnectionString = new NpgsqlConnectionStringBuilder(connectionString)
    {
        SslMode = builder.Environment.IsDevelopment() ? SslMode.Prefer : SslMode.Require
    }.ConnectionString;

    options.UseNpgsql(postgresConnectionString);
});

builder.Services.AddIdentityModule(builder.Configuration, builder.Environment);
builder.Services.AddScoped<IAccessService, AccessService>();
builder.Services.AddScoped<GrantService>();
builder.Services.AddLibraryModule();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo { Title = "TESTALUME API", Version = "v1" });
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT"
    });
    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme { Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" } },
            new List<string>()
        }
    });
});

var app = builder.Build();

if (await AdminCli.TryRunAsync(app.Services, args))
{
    return;
}

app.UseExceptionHandler();
app.UseStatusCodePages();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseRouting();
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers().RequireAuthorization();

app.Run();

public partial class Program;
