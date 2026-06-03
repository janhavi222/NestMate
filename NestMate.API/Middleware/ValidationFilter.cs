using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace NestMate.API.Middleware;

/// <summary>
/// Action filter that automatically returns 400 BadRequest when model validation fails.
/// Eliminates the need for repetitive ModelState.IsValid checks in controllers.
/// </summary>
public class ValidationFilter : IActionFilter
{
    public void OnActionExecuting(ActionExecutingContext context)
    {
        if (!context.ModelState.IsValid)
        {
            var errors = context.ModelState
                .Where(e => e.Value?.Errors.Count > 0)
                .ToDictionary(
                    kvp => kvp.Key,
                    kvp => kvp.Value!.Errors.Select(e => e.ErrorMessage).ToArray()
                );

            context.Result = new BadRequestObjectResult(new
            {
                success = false,
                message = "Validation failed",
                errors,
                timestamp = DateTime.UtcNow
            });
        }
    }

    public void OnActionExecuted(ActionExecutedContext context) { }
}
