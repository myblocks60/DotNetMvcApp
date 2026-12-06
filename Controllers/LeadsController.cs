using dot_net.Services;
using Microsoft.AspNetCore.Mvc;

namespace dot_net.Controllers;

public class LeadsController : CrmControllerBase
{
    private readonly CrmContextService _ctx;
    private readonly OperationsService _data;

    public LeadsController(CrmContextService ctx, OperationsService data)
    {
        _ctx = ctx;
        _data = data;
    }

    public async Task<IActionResult> Index()
    {
        var shell = await LoadShellAsync(_ctx, "leads", "leads");
        var model = await _data.GetLeadsAsync(shell.SelectedPropertyId);
        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> UpdateStatus(int leadId, string status)
    {
        await _data.UpdateLeadStatusAsync(leadId, status);
        TempData["Toast"] = $"Lead #{leadId} moved to {status.Replace("_", " ")}.";
        return RedirectToAction(nameof(Index));
    }
}
