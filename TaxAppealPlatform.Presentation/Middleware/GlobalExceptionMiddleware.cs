using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;

namespace TaxAppealPlatform.Presentation.Middleware;

/// <summary>
/// Global exception handling middleware.
/// 
/// This middleware catches all unhandled exceptions and converts them to
/// user-friendly error responses. This is the last line of defense for
/// exception handling in the request pipeline.
/// 
/// Clean Architecture principle: Exceptions from Domain/Application layers
/// are caught here and translated to HTTP responses. Technical details are
/// logged but not exposed to users (security best practice).
/// 
/// Exception handling strategy:
/// - Domain exceptions -> 400 Bad Request with user-friendly message
/// - Validation exceptions -> 400 Bad Request with validation errors
/// - Not found exceptions -> 404 Not Found
/// - Unauthorized exceptions -> 401 Unauthorized
/// - Other exceptions -> 500 Internal Server Error (details logged, generic message to user)
/// </summary>
public class GlobalExceptionMiddleware
{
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
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var correlationId = context.Items["CorrelationId"]?.ToString() ?? "unknown";
        var isDevelopment = context.RequestServices.GetRequiredService<IHostEnvironment>().IsDevelopment();
        
        // Log the exception with full details (for debugging)
        _logger.LogError(exception,
            "Unhandled exception: {Message} [CorrelationId: {CorrelationId}]\nStack Trace: {StackTrace}",
            exception.Message,
            correlationId,
            exception.StackTrace);

        // Determine HTTP status code and user message
        var (statusCode, message) = exception switch
        {
            ArgumentException argEx => (HttpStatusCode.BadRequest, argEx.Message),
            InvalidOperationException invOpEx => (HttpStatusCode.BadRequest, invOpEx.Message),
            UnauthorizedAccessException => (HttpStatusCode.Unauthorized, "You are not authorized to perform this action."),
            KeyNotFoundException => (HttpStatusCode.NotFound, "The requested resource was not found."),
            FluentValidation.ValidationException valEx => (HttpStatusCode.BadRequest, "Validation failed. Please check your input."),
            _ => (HttpStatusCode.InternalServerError, "An error occurred while processing your request.")
        };

        // Create error response
        context.Response.StatusCode = (int)statusCode;
        context.Response.ContentType = "application/json";

        object errorResponse;
        
        // In development, include more details
        if (isDevelopment)
        {
            errorResponse = new
            {
                error = new
                {
                    message = message,
                    exceptionType = exception.GetType().Name,
                    exceptionMessage = exception.Message,
                    innerException = exception.InnerException?.Message,
                    stackTrace = exception.StackTrace,
                    correlationId = correlationId,
                    timestamp = DateTime.UtcNow
                }
            };
        }
        else
        {
            errorResponse = new
            {
                error = new
                {
                    message = message,
                    correlationId = correlationId,
                    timestamp = DateTime.UtcNow
                }
            };
        }

        var json = JsonSerializer.Serialize(errorResponse, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });

        await context.Response.WriteAsync(json);
    }
}

