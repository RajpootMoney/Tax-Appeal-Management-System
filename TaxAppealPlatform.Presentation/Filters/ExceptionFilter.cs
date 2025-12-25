using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace TaxAppealPlatform.Presentation.Filters;

/// <summary>
/// Exception filter for controllers.
/// 
/// This filter catches exceptions thrown in controller actions.
/// However, GlobalExceptionMiddleware is the primary exception handler.
/// This filter is useful for controller-specific exception handling.
/// 
/// Note: GlobalExceptionMiddleware handles exceptions at a higher level,
/// so this filter may not be called for all exceptions.
/// </summary>
public class ExceptionFilter : IExceptionFilter
{
    private readonly ILogger<ExceptionFilter> _logger;

    public ExceptionFilter(ILogger<ExceptionFilter> logger)
    {
        _logger = logger;
    }

    public void OnException(ExceptionContext context)
    {
        _logger.LogError(context.Exception,
            "Exception in controller {Controller}, action {Action}",
            context.RouteData.Values["controller"],
            context.RouteData.Values["action"]);

        // Let GlobalExceptionMiddleware handle the exception
        // This filter is mainly for logging controller-specific exceptions
    }
}

