using dot_net.Models;
using dot_net.Services;
using Microsoft.AspNetCore.Mvc;

namespace dot_net.Controllers;

public abstract class CrmControllerBase : Controller
{
    protected const string CurrencyCookie = "mb_currency";
    protected const string PropertyCookie = "mb_property";

    protected string GetDisplayCurrency() =>
        Request.Cookies[CurrencyCookie] ?? "USD";

    protected int? GetSelectedPropertyId() =>
        int.TryParse(Request.Cookies[PropertyCookie], out var pid) && pid > 0 ? pid : null;

    protected async Task<ShellContext> LoadShellAsync(CrmContextService ctx, string activeNav, string helpKey)
    {
        var shell = await ctx.BuildShellContextAsync(activeNav, helpKey, GetDisplayCurrency(), GetSelectedPropertyId());
        ViewBag.Shell = shell;
        return shell;
    }
}
