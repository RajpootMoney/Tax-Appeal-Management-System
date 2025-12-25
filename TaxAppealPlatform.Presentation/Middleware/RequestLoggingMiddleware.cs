namespace TaxAppealPlatform.Presentation.Middleware;

/// <summary>
/// Middleware for logging HTTP requests.
/// 
/// This middleware logs all incoming requests with key information:
/// - HTTP method and path
/// - Response status code
/// - Request duration
/// - Correlation ID (from CorrelationIdMiddleware)
/// 
/// This is useful for:
/// - Performance monitoring
/// - Security auditing
/// - Debugging production issues
/// 
/// In a production system, you might use structured logging (Serilog, NLog)
/// and send logs to a centralized system (Application Insights, ELK stack).
/// </summary>
public class RequestLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestLoggingMiddleware> _logger;

    public RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var startTime = DateTime.UtcNow;
        var correlationId = context.Items["CorrelationId"]?.ToString() ?? "unknown";

        // Log request start
        _logger.LogInformation(
            "Request started: {Method} {Path} [CorrelationId: {CorrelationId}]",
            context.Request.Method,
            context.Request.Path,
            correlationId);

        try
        {
            await _next(context);
        }
        finally
        {
            var duration = DateTime.UtcNow - startTime;
            var statusCode = context.Response.StatusCode;

            // Log request completion
            _logger.LogInformation(
                "Request completed: {Method} {Path} {StatusCode} in {Duration}ms [CorrelationId: {CorrelationId}]",
                context.Request.Method,
                context.Request.Path,
                statusCode,
                duration.TotalMilliseconds,
                correlationId);
        }
    }
}

