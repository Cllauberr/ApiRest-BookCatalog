using Microsoft.EntityFrameworkCore;
using api_rest.Persistence.Context;
using api_rest.Domain.Repositories;
using api_rest.Persistence.Repositories;
using api_rest.Domain.Services;
using api_rest.Services;
using api_rest.Infrastructure.Api;
using api_rest.Infrastructure.Persistence;
using api_rest.Modules.Authorization;
using api_rest.Modules.Identity;
using api_rest.Modules.Library;
using api_rest.Testalume.Persistence;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerUI;
using System.Reflection;
using Npgsql;

var builder = WebApplication.CreateBuilder(args);
var testalumeEnabled = builder.Configuration.GetValue<bool>("Testalume:Enabled");

// Add services to the container.
builder.Services.AddApiConventions(testalumeEnabled);

// Database
builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseSqlite(
        builder.Configuration.GetConnectionString("DefaultConnection")
        ?? "Data Source=api-rest.db");
});

// Repositories
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// Services
builder.Services.AddScoped<ICategoryService, api_rest.Services.CategoryService>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<LegacyUserBootstrap>();

// JWT Authentication
var securityKeyBytes = Encoding.UTF8.GetBytes(
    builder.Configuration["SecurityKey"]
    ?? throw new InvalidOperationException("A JWT signing key is required in SecurityKey."));
if (securityKeyBytes.Length < 32)
{
    throw new InvalidOperationException("SecurityKey must contain at least 32 bytes.");
}

if (testalumeEnabled)
{
    var testalumeKey = builder.Configuration["Testalume:Jwt:SecurityKey"];
    if (string.IsNullOrEmpty(testalumeKey) || testalumeKey == builder.Configuration["SecurityKey"])
        throw new InvalidOperationException("Testalume:Jwt:SecurityKey must be set and differ from the legacy signing key.");

    var connectionString = builder.Configuration.GetConnectionString("Testalume")
        ?? throw new InvalidOperationException("ConnectionStrings:Testalume is required when Testalume is enabled.");
    var postgresConnectionString = new NpgsqlConnectionStringBuilder(connectionString)
    {
        SslMode = builder.Environment.IsDevelopment() ? SslMode.Prefer : SslMode.Require
    }.ConnectionString;

    builder.Services.AddDbContext<TestalumeDbContext>(options => options.UseNpgsql(postgresConnectionString));
    builder.Services.AddIdentityModule(builder.Configuration, builder.Environment);
    builder.Services.AddScoped<IAccessService, AccessService>();
    builder.Services.AddScoped<GrantService>();
    builder.Services.AddLibraryModule();
}

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ClockSkew = TimeSpan.Zero,
            ValidIssuer = builder.Configuration["Issuer"],
            ValidAudience = builder.Configuration["Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(securityKeyBytes)
        };
    });

builder.Services.AddAuthorization();

// Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "API REST - Catálogo de Livros",
        Version = "v1",
        Description = "Uma API REST para gerenciamento de catálogo de livros desenvolvida em .NET 10",
        Contact = new OpenApiContact
        {
            Name = "Clauber",
            Email = "clauber@exemplo.com"
        },
        License = new OpenApiLicense
        {
            Name = "MIT",
            Url = new Uri("https://opensource.org/licenses/MIT")
        }
    });

    // Configuração para JWT Bearer
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "Informe o token JWT retornado pelo endpoint de login.",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement()
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            new List<string>()
        }
    });

    // Adiciona exemplos de servidor
    c.AddServer(new OpenApiServer
    {
        Url = "http://localhost:5000",
        Description = "Servidor de Desenvolvimento (HTTP)"
    });

    c.AddServer(new OpenApiServer
    {
        Url = "https://localhost:5001",
        Description = "Servidor de Desenvolvimento (HTTPS)"
    });

    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
    {
        c.IncludeXmlComments(xmlPath);
    }
});

var app = builder.Build();

if (args is ["admin", ..] && !testalumeEnabled)
    throw new InvalidOperationException("Enable Testalume before running administrative commands.");

if (testalumeEnabled && await AdminCli.TryRunAsync(app.Services, args))
    return;

// Configure the HTTP request pipeline.
app.UseSwagger(c =>
{
    c.RouteTemplate = "swagger/{documentName}/swagger.json";
});

app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "API REST - Catálogo de Livros v1");
    c.RoutePrefix = string.Empty; // Para abrir Swagger na raiz (http://localhost:5000)
    c.DisplayRequestDuration();
    c.EnableDeepLinking();
    c.EnableFilter();
    c.ShowExtensions();
    c.EnableValidator();
    c.SupportedSubmitMethods(SubmitMethod.Get, SubmitMethod.Post, SubmitMethod.Put, SubmitMethod.Delete, SubmitMethod.Patch);
});

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}

if (testalumeEnabled)
{
    app.UseWhen(context => context.Request.Path.StartsWithSegments("/api/v1"), branch =>
    {
        branch.UseExceptionHandler();
        branch.UseStatusCodePages();
    });
}

// Initialize database
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    var bootstrap = scope.ServiceProvider.GetRequiredService<LegacyUserBootstrap>();
    bootstrap.ValidateConfiguration();
    context.Database.Migrate();
    await bootstrap.CreateIfConfiguredAsync();
}

app.UseStaticFiles();
app.UseCors();
app.UseRouting();
if (testalumeEnabled)
    app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();

public partial class Program;
