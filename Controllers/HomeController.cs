using System.Diagnostics;
using dot_net.Models;
using dot_net.Services;
using Microsoft.AspNetCore.Mvc;

namespace dot_net.Controllers;

public class HomeController : CrmControllerBase
{
    private readonly CrmContextService _ctx;
    private readonly DashboardService _data;

    public HomeController(CrmContextService ctx, DashboardService data)
    {
        _ctx = ctx;
        _data = data;
    }

    public async Task<IActionResult> Index()
    {
        var shell = await LoadShellAsync(_ctx, "dashboard", "dashboard");
        var model = await _data.GetDashboardAsync(shell.SelectedPropertyId);
        return View(model);
    }

    [HttpPost]
    public IActionResult SetContext(string? currency, string? propertyId, string? returnUrl)
    {
        if (!string.IsNullOrWhiteSpace(currency))
        {
            Response.Cookies.Append(CurrencyCookie, currency.ToUpperInvariant(),
                new CookieOptions { Expires = DateTimeOffset.UtcNow.AddDays(30), IsEssential = true });
        }

        if (propertyId is not null)
        {
            if (int.TryParse(propertyId, out var pid) && pid > 0)
            {
                Response.Cookies.Append(PropertyCookie, pid.ToString(),
                    new CookieOptions { Expires = DateTimeOffset.UtcNow.AddDays(30), IsEssential = true });
            }
            else
            {
                Response.Cookies.Delete(PropertyCookie);
            }
        }

        if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
            return Redirect(returnUrl);

        return RedirectToAction(nameof(Index));
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
