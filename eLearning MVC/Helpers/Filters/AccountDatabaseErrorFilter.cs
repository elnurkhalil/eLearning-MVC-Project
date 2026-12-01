using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;
namespace eLearning_MVC.Helpers.Filters;
public sealed class AccountDatabaseErrorFilter : IActionFilter
{
    private readonly ILogger<AccountDatabaseErrorFilter> _logger;
    public AccountDatabaseErrorFilter(ILogger<AccountDatabaseErrorFilter> logger) => _logger = logger;
    public void OnActionExecuting(ActionExecutingContext context)
    {
        if (context.Controller is not eLearning_MVC.Controllers.AccountController) return;
        if (context.ActionArguments.TryGetValue("model", out var model)) context.HttpContext.Items["AccountModel"] = model;
    }
    public void OnActionExecuted(ActionExecutedContext context)
    {
        if (context.Controller is not eLearning_MVC.Controllers.AccountController controller ||
            (context.Exception is not DbUpdateException && context.Exception is not Microsoft.Data.SqlClient.SqlException)) return;
        var action = context.RouteData.Values["action"]?.ToString();
        if (action is not ("Login" or "Register")) return;
        _logger.LogError(context.Exception, "Account database operation failed");
        controller.ModelState.AddModelError(string.Empty, "Could not connect to the database. Please try again later or check the SQL Server connection.");
        context.HttpContext.Items.TryGetValue("AccountModel", out var model);
        context.Result = controller.View(action, model);
        context.ExceptionHandled = true;
    }
}
