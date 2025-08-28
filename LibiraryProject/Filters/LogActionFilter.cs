using Microsoft.AspNetCore.Mvc.Filters;
using System.Diagnostics;

namespace LibraryProject.Filters
{
    public class LogActionFilter : Attribute ,IActionFilter
    {
        public void OnActionExecuting(ActionExecutingContext context)
        {
            Console.WriteLine($"theeeee [LOG] Action {context.ActionDescriptor.DisplayName} is executing...");
        }

        public void OnActionExecuted(ActionExecutedContext context)
        {
           Console.WriteLine($"theeeeee [LOG] Action {context.ActionDescriptor.DisplayName} executed.");
        }
    }
}