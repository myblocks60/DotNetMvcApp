using dot_net.Services;
using Microsoft.AspNetCore.Mvc;

namespace dot_net.Controllers;

public class GuestsController : CrmControllerBase
{
    private readonly CrmContextService _ctx;
    private readonly CrmDataService _data;

    public GuestsController(CrmContextService ctx, CrmDataService data)
    {
        _ctx = ctx;
        _data = data;
    }

    public async Task<IActionResult> Index(string? q, string? tier, string? channel)
    {
        var shell = await LoadShellAsync(_ctx, "guests", "guests");
        var model = await _data.GetGuestsAsync(shell.SelectedPropertyId, q, tier, channel);
        return View(model);
    }

    public async Task<IActionResult> Details(int id)
    {
        await LoadShellAsync(_ctx, "guests", "guest_detail");
        var model = await _data.GetGuestDetailAsync(id);
        if (model is null) return NotFound();
        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> ToggleConsent(int consentId, int guestId, string status)
    {
        await _data.ToggleConsentAsync(consentId, status);
        TempData["Toast"] = $"Consent updated to {status}.";
        return RedirectToAction(nameof(Details), new { id = guestId });
    }

    public async Task<IActionResult> MergeQueue()
    {
        await LoadShellAsync(_ctx, "merge_queue", "merge_queue");
        var items = await _data.GetMergeQueueAsync();
        return View(items);
    }

    [HttpPost]
    public async Task<IActionResult> MergeDecision(int mergeId, string decision)
    {
        await _data.UpdateMergeStatusAsync(mergeId, decision);
        TempData["Toast"] = $"Merge request marked as {decision}.";
        return RedirectToAction(nameof(MergeQueue));
    }
}
