using Microsoft.AspNetCore.Mvc.Filters;

namespace WebAPIAuth.Filters
{
    public class LoggingActionFilter : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        { // ActionExecutingContext is like a bag of information that contains details about the action being executed, such as the controller, action name, and action arguments.
           
            Console.WriteLine("========== BEFORE ACTION ==========");

            Console.WriteLine($"Controller : {context.Controller.GetType().Name}");
            Console.WriteLine($"Action     : {context.ActionDescriptor.DisplayName}");

            foreach (var argument in context.ActionArguments)
            {
                Console.WriteLine($"{argument.Key} = {argument.Value}");
            }

            base.OnActionExecuting(context);
        }

        public override void OnActionExecuted(ActionExecutedContext context)
        {
            Console.WriteLine("========== AFTER ACTION ==========");

            Console.WriteLine($"Exception : {context.Exception}");

            base.OnActionExecuted(context);
        }
    }
}
