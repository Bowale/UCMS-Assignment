using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace UCMSAssignment3.Filters;

public class FooterFilter : Attribute, IResultFilter
{
    private const string FooterMessage = "Conestoga College - UCMS © 2026 – Confidential Academic System";

    public void OnResultExecuting(ResultExecutingContext context)
    {
        if (context.Result is ViewResult viewResult)
        {
            viewResult.ViewData["FooterMessage"] = FooterMessage;
        }

        Console.WriteLine("Before Result");
    }

    public void OnResultExecuted(ResultExecutedContext context)
    {
        Console.WriteLine($"After Result: {DateTime.Now}");
    }
}
