using Microsoft.AspNetCore.Mvc.Filters;

namespace UCMSAssignment3.Filters;

public class ActivityLogFilter : Attribute, IActionFilter
{
    private const string StartTimeKey = "ActivityLogFilter.StartTime";

    public void OnActionExecuting(ActionExecutingContext context)
    {
        var username = context.HttpContext.User.Identity?.IsAuthenticated == true
            ? context.HttpContext.User.Identity?.Name ?? "AuthenticatedUser"
            : "Guest";
        var controller = context.RouteData.Values["controller"]?.ToString() ?? "UnknownController";
        var action = context.RouteData.Values["action"]?.ToString() ?? "UnknownAction";
        var startTime = DateTimeOffset.UtcNow;

        context.HttpContext.Items[StartTimeKey] = startTime;

        Console.WriteLine($"Before Action: User={username} Controller={controller} Action={action} Time={startTime}");
    }

    public void OnActionExecuted(ActionExecutedContext context)
    {
        var controller = context.RouteData.Values["controller"]?.ToString() ?? "UnknownController";
        var action = context.RouteData.Values["action"]?.ToString() ?? "UnknownAction";
        var endTime = DateTimeOffset.UtcNow;
        var wasSuccessful = context.Exception is null || context.ExceptionHandled;

        if (context.HttpContext.Items.TryGetValue(StartTimeKey, out var value) && value is DateTimeOffset startTime)
        {
            var duration = endTime - startTime;
            Console.WriteLine($"After Action: Controller={controller} Action={action} Duration={duration.TotalMilliseconds} ms Success={wasSuccessful}");
            return;
        }

        Console.WriteLine($"After Action: Controller={controller} Action={action} Success={wasSuccessful}");
    }
}
