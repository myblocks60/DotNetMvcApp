using dot_net.Services;
using Microsoft.AspNetCore.Mvc;

namespace dot_net.Controllers;

public class GrowthController : CrmControllerBase
{
    private readonly CrmContextService _ctx;
    private readonly CrmDataService _data;

    public GrowthController(CrmContextService ctx, CrmDataService data)
    {
        _ctx = ctx;
        _data = data;
    }

    public async Task<IActionResult> Index()
    {
        var shell = await LoadShellAsync(_ctx, "growth", "campaigns");
        var model = await _data.GetGrowthAsync(shell.SelectedPropertyId);
        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> ToggleJourney(int journeyId, bool isActive)
    {
        await _data.ToggleJourneyAsync(journeyId, isActive);
        TempData["Toast"] = isActive ? "Journey workflow activated." : "Journey workflow paused.";
        return RedirectToAction(nameof(Index));
    }
}
