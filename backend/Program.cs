using Microsoft.EntityFrameworkCore;
using api_rest.Persistence.Context;
using api_rest.Modules.Catalog;
using api_rest.Modules.Identity;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerUI;
using System.Text.Json.Serialization;
using System.Reflection;
using Npgsql;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

// Database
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

builder.Services.AddCatalogModule();
builder.Services.AddIdentityModule(builder.Configuration);
builder.Services.AddProblemDetails();

// Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "API REST - Catálogo de Livros",
        Version = "v1",
        Description = "Uma API REST para gerenciamento de catálogo de livros desenvolvida em .NET 8",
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

app.UseStaticFiles();
app.UseCors();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
