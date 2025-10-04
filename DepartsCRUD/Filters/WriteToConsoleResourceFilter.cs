using System;
using Microsoft.AspNetCore.Mvc.Filters;

namespace DepartsCRUD.Filters;

public class WriteToConsoleResourceFilter : Attribute,IResourceFilter
{
    public void OnResourceExecuting(ResourceExecutingContext context)
    {
        Console.WriteLine($"Excuting {context.ActionDescriptor.DisplayName}");
    }
    public void OnResourceExecuted(ResourceExecutedContext context)
    {
        Console.WriteLine($"Excuted {context.ActionDescriptor.DisplayName}");
    }
}
