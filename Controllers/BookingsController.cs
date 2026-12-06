using dot_net.Services;
using Microsoft.AspNetCore.Mvc;

namespace dot_net.Controllers;

public class BookingsController : CrmControllerBase
{
    private readonly CrmContextService _ctx;
    private readonly CrmDataService _data;

    public BookingsController(CrmContextService ctx, CrmDataService data)
    {
        _ctx = ctx;
        _data = data;
    }

    public async Task<IActionResult> Index(string? status, string? channel)
    {
        var shell = await LoadShellAsync(_ctx, "bookings", "dashboard");
        var model = await _data.GetBookingsAsync(shell.SelectedPropertyId, status, channel);
        return View(model);
    }
}
