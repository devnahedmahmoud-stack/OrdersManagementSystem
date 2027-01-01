using Microsoft.AspNetCore.Mvc.Filters;

namespace Orders.Filters
{
    public class AuditChangesAttribute<T>:ActionFilterAttribute
    {
        public override void OnActionExecuted(ActionExecutedContext context)
        {
            var logger=context.HttpContext.RequestServices.GetRequiredService<ILogger<AuditChangesAttribute<T>>>();
            var who = context.HttpContext.User.FindFirst("name")?.Value ?? "nobody";
            logger.LogInformation
                (
                "Audit {who} ran {action} on {type} {id} => {result}",
                who,
                context.RouteData.Values["action"],
                typeof(T).Name,
                context.RouteData.Values["id"],

                context.Result?.GetType().Name
                );
        }
    }
}
