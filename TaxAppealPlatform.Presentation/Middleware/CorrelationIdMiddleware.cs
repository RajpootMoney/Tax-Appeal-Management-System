namespace TaxAppealPlatform.Presentation.Middleware;

/// <summary>
/// Middleware for adding correlation IDs to requests.
/// 
/// Correlation IDs are unique identifiers for each HTTP request that allow
/// tracing requests across services and logs. This is essential for debugging
/// and monitoring in production systems.
/// 
/// The correlation ID is:
/// - Generated if not present in request headers
/// - Added to response headers
/// - Stored in HttpContext.Items for use in controllers/services
/// - Can be used in logging to trace request flow
/// </summary>
public class CorrelationIdMiddleware
{
    private readonly RequestDelegate _next;
    private const string CorrelationIdHeader = "X-Correlation-ID";

    public CorrelationIdMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // Check if correlation ID exists in request headers
        var correlationId = context.Request.Headers[CorrelationIdHeader].FirstOrDefault();

        // Generate new correlation ID if not present
        if (string.IsNullOrEmpty(correlationId))
        {
            correlationId = Guid.NewGuid().ToString();
        }

        // Add to response headers so clients can track requests
        context.Response.Headers[CorrelationIdHeader] = correlationId;

        // Store in HttpContext.Items for use throughout the request pipeline
        context.Items["CorrelationId"] = correlationId;

        // Continue to next middleware
        await _next(context);
    }
}

