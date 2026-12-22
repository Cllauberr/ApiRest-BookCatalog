using System.Text.Json.Serialization;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ApplicationParts;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Formatters;
using Microsoft.AspNetCore.Mvc.ModelBinding.Metadata;
using Microsoft.Extensions.Options;

namespace api_rest.Infrastructure.Api;

public static class ApiSetup
{
    public static IServiceCollection AddApiConventions(this IServiceCollection services, bool testalumeEnabled)
    {
        services.AddControllers(options =>
            {
                options.ModelMetadataDetailsProviders.Add(new TestalumeValidationMetadataProvider());
            })
            .ConfigureApplicationPartManager(manager =>
            {
                if (!testalumeEnabled)
                    manager.FeatureProviders.Add(new DisabledTestalumeControllers());
            })
            .AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
            });

        services.AddSingleton<IConfigureOptions<MvcOptions>, TestalumeJsonFormatterSetup>();
        services.AddProblemDetails(options =>
        {
            options.CustomizeProblemDetails = context =>
            {
                if (context.HttpContext.Request.Path.StartsWithSegments("/api/v1"))
                    ProblemDetailsDefaults.Apply(context);
            };
        });
        services.AddExceptionHandler<ApiExceptionHandler>();
        return services;
    }

    private sealed class TestalumeValidationMetadataProvider : IValidationMetadataProvider
    {
        private readonly SystemTextJsonValidationMetadataProvider _provider = new();

        public void CreateValidationMetadata(ValidationMetadataProviderContext context)
        {
            if (context.Key.ContainerType?.Namespace?.StartsWith("api_rest.Modules.", StringComparison.Ordinal) == true)
                _provider.CreateValidationMetadata(context);
        }
    }

    private sealed class TestalumeJsonFormatterSetup(ILoggerFactory loggerFactory) : IConfigureOptions<MvcOptions>
    {
        public void Configure(MvcOptions options)
        {
            var json = new JsonOptions { AllowInputFormatterExceptionMessages = false };
            json.JsonSerializerOptions.NumberHandling = JsonNumberHandling.Strict;
            json.JsonSerializerOptions.UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow;
            json.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter(allowIntegerValues: false));
            options.InputFormatters.Insert(0, new TestalumeJsonInputFormatter(
                json, loggerFactory.CreateLogger<SystemTextJsonInputFormatter>()));
        }
    }

    private sealed class TestalumeJsonInputFormatter(
        JsonOptions options, ILogger<SystemTextJsonInputFormatter> logger)
        : SystemTextJsonInputFormatter(options, logger)
    {
        public override bool CanRead(InputFormatterContext context) =>
            context.HttpContext.Request.Path.StartsWithSegments("/api/v1") && base.CanRead(context);
    }

    private sealed class DisabledTestalumeControllers : IApplicationFeatureProvider<ControllerFeature>
    {
        public void PopulateFeature(IEnumerable<ApplicationPart> parts, ControllerFeature feature)
        {
            foreach (var controller in feature.Controllers
                .Where(type => type.Namespace?.StartsWith("api_rest.Modules.", StringComparison.Ordinal) == true)
                .ToArray())
            {
                feature.Controllers.Remove(controller);
            }
        }
    }
}
