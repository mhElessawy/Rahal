using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;
using RahalWeb.Models;

namespace RahalWeb.Filters;

public sealed class ReportPermissionFilter(RahalWebContext db) : IAsyncActionFilter
{
    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var controller = context.RouteData.Values["controller"]?.ToString()?.ToUpperInvariant();
        var action = context.RouteData.Values["action"]?.ToString()?.ToUpperInvariant();
        Func<PasswordDatum, bool>? canView = (controller, action) switch
        {
            ("BILLS", "INDEX" or "EXPORTTOEXCEL") => user => user.ReportCollection,
            ("DEBITPAYINFOES", "INDEXREPORT") => user => user.ReportDebitCollection,
            ("DEBITINFOES", "INDEXREPORT") => user => user.ReportDebitAddition,
            ("PURSHASES", "INDEXREPORT") => user => user.ReportExpenses,
            ("CONTRACTDETAILS", "INDEXREPORTAUDIT") => user => user.ReportCollectionAudit,
            ("CONTRACTDETAILS", "INDEXSTOPPED") => user => user.ReportStoppedEmployees,
            ("EMPLOYEETAKEMONEYS", "INDEXREPORTTAKEMONEY" or "EXPORTTOEXCEL") => user => user.ReportEmployeeCustody,
            ("COMPANYDEBITS", "INDEXPRINT") => user => user.ReportCompanyDebitsSummary,
            ("COMPANYDEBITDETAILS", "INDEX") => user => user.ReportCompanyDebitsDetails,
            _ => null
        };

        if (canView != null)
        {
            var userId = context.HttpContext.Session.GetInt32("UserId");
            var user = await db.PasswordData.AsNoTracking()
                .FirstOrDefaultAsync(u => u.Id == userId && u.DeleteFlag == 0);
            if (user == null || !user.ReportsView || !canView(user))
            {
                context.Result = new StatusCodeResult(StatusCodes.Status403Forbidden);
                return;
            }
        }

        await next();
    }
}
