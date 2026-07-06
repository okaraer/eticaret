using System.Text.Json;
using ECommerce.Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.API.Middleware;

public sealed class GlobalExceptionMiddleware
{
    private static readonly JsonSerializerOptions SerializerOptions = new(JsonSerializerDefaults.Web);

    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;

    public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception occurred.");
            await HandleExceptionAsync(context, ex);
        }
    }

    private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/problem+json";

        // UserFriendlyException is the single exception type business/validation logic should
        // throw for client-facing errors. This guarantees the API always returns one predictable
        // JSON shape ({ title, status, detail, errors, traceId }) that the client can reliably parse,
        // instead of having to special-case many different .NET exception types.
        if (exception is UserFriendlyException userFriendlyException)
        {
            var validationProblem = new ValidationProblemDetails
            {
                Type = "https://tools.ietf.org/html/rfc9110",
                Title = userFriendlyException.Message,
                Status = userFriendlyException.StatusCode
            };

            foreach (var (property, messages) in userFriendlyException.Errors)
            {
                validationProblem.Errors[property] = messages;
            }

            validationProblem.Extensions["traceId"] = context.TraceIdentifier;

            context.Response.StatusCode = userFriendlyException.StatusCode;
            await context.Response.WriteAsync(JsonSerializer.Serialize(validationProblem, SerializerOptions));
            return;
        }

        // Any other exception is unexpected: never leak internal details (e.g. raw DB errors) to the client.
        var problemDetails = new ProblemDetails
        {
            Type = "https://tools.ietf.org/html/rfc9110",
            Title = "Sunucu tarafýnda beklenmeyen bir hata oluþtu.",
            Status = StatusCodes.Status500InternalServerError,
            Detail = "Lütfen daha sonra tekrar deneyiniz."
        };
        problemDetails.Extensions["traceId"] = context.TraceIdentifier;

        context.Response.StatusCode = StatusCodes.Status500InternalServerError;
        await context.Response.WriteAsync(JsonSerializer.Serialize(problemDetails, SerializerOptions));
    }
}
