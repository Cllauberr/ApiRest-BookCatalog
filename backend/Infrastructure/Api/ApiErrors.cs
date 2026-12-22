using System.Diagnostics;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace api_rest.Infrastructure.Api;

/// <summary>Falha esperada de uma operação, convertida em ProblemDetails.</summary>
public sealed class ApiException(int status, string? detail = null, string? code = null) : Exception(detail)
{
    public int Status { get; } = status;
    public string? Code { get; } = code;
    public string? Detail { get; } = detail;

    public static ApiException Invalid(string detail) => new(StatusCodes.Status400BadRequest, detail);
    public static ApiException Unauthorized(string? detail = null, string? code = null) => new(StatusCodes.Status401Unauthorized, detail, code);
    public static ApiException Forbidden() => new(StatusCodes.Status403Forbidden);
    public static ApiException NotFound() => new(StatusCodes.Status404NotFound);
    public static ApiException Conflict(string detail, string? code = null) => new(StatusCodes.Status409Conflict, detail, code);
}

internal sealed class ApiExceptionHandler(IProblemDetailsService problemDetails) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken cancellationToken)
    {
        var (status, detail, code) = exception switch
        {
            ApiException api => (api.Status, api.Detail, api.Code),
            DbUpdateConcurrencyException => (StatusCodes.Status409Conflict, "The resource changed. Reload and try again.", null),
            DbUpdateException { InnerException: PostgresException { SqlState: PostgresErrorCodes.UniqueViolation } } =>
                (StatusCodes.Status409Conflict, "The operation conflicts with an existing record.", null),
            BadHttpRequestException bad => (bad.StatusCode, null, null),
            _ => (0, (string?)null, (string?)null)
        };

        if (status == 0)
        {
            return false;
        }

        context.Response.StatusCode = status;
        var problem = new ProblemDetails { Status = status, Detail = detail };
        if (code is not null)
        {
            problem.Extensions["code"] = code;
        }

        return await problemDetails.TryWriteAsync(new ProblemDetailsContext { HttpContext = context, ProblemDetails = problem });
    }
}

internal static class ProblemDetailsDefaults
{
    public static void Apply(ProblemDetailsContext context)
    {
        var problem = context.ProblemDetails;
        var status = problem.Status ?? context.HttpContext.Response.StatusCode;
        problem.Instance ??= context.HttpContext.Request.Path;
        problem.Extensions.TryAdd("code", status switch
        {
            400 => "validation_error",
            401 => "unauthorized",
            403 => "forbidden",
            404 => "not_found",
            409 => "conflict",
            412 => "precondition_failed",
            413 => "payload_too_large",
            415 => "unsupported_media_type",
            428 => "precondition_required",
            429 => "rate_limited",
            _ => "internal_error"
        });
        problem.Extensions["traceId"] = Activity.Current?.Id ?? context.HttpContext.TraceIdentifier;
    }
}
