using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using FluentValidation;

namespace TaxAppealPlatform.Presentation.Filters;

/// <summary>
/// Action filter for model validation.
/// 
/// This filter validates model state before the action executes.
/// If validation fails, it returns a 400 Bad Request with validation errors.
/// 
/// This complements FluentValidation validators in the Application layer.
/// ASP.NET Core model binding validation happens first, then FluentValidation.
/// </summary>
public class ValidationActionFilter : IActionFilter
{
    private readonly ILogger<ValidationActionFilter> _logger;

    public ValidationActionFilter(ILogger<ValidationActionFilter> logger)
    {
        _logger = logger;
    }

    public void OnActionExecuting(ActionExecutingContext context)
    {
        if (!context.ModelState.IsValid)
        {
            var errors = context.ModelState
                .Where(x => x.Value?.Errors.Count > 0)
                .Select(x => new
                {
                    field = x.Key,
                    errors = x.Value?.Errors.Select(e => e.ErrorMessage)
                })
                .ToList();

            _logger.LogWarning("Model validation failed: {Errors}", 
                string.Join(", ", errors.SelectMany(e => e.errors ?? Enumerable.Empty<string>())));

            context.Result = new BadRequestObjectResult(new
            {
                error = "Validation failed",
                errors = errors
            });
        }
    }

    public void OnActionExecuted(ActionExecutedContext context)
    {
        // No action needed after action executes
    }
}

