using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.ViewFeatures;

namespace UCMSAssignment3.Filters;

public class GlobalExceptionFilter : Attribute, IExceptionFilter
{
    public void OnException(ExceptionContext context)
    {
        Console.WriteLine(context.Exception.Message);
        Console.WriteLine(context.Exception.StackTrace);

        var tempDataFactory = context.HttpContext.RequestServices.GetService<ITempDataDictionaryFactory>();
        var tempData = tempDataFactory?.GetTempData(context.HttpContext);
        if (tempData is not null)
            tempData["ErrorMessage"] = "Something went wrong while processing your request. Please try again later.";

        context.Result = new RedirectToActionResult("Error", "Home", null);
        context.ExceptionHandled = true;
    }
}
