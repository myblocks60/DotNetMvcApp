using dot_net.Services;
using Microsoft.AspNetCore.Mvc;

namespace dot_net.Controllers;

public class ReputationController : CrmControllerBase
{
    private readonly CrmContextService _ctx;
    private readonly CrmDataService _data;

    public ReputationController(CrmContextService ctx, CrmDataService data)
    {
        _ctx = ctx;
        _data = data;
    }

    public async Task<IActionResult> Index()
    {
        var shell = await LoadShellAsync(_ctx, "reputation", "feedback");
        var model = await _data.GetReputationAsync(shell.SelectedPropertyId);
        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> UpdateTicket(int ticketId, string status)
    {
        await _data.UpdateTicketStatusAsync(ticketId, status);
        TempData["Toast"] = $"Ticket #{ticketId} updated to {status}.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> UpdateReview(int reviewId, string approvalStatus, string? draftReply)
    {
        await _data.UpdateReviewApprovalAsync(reviewId, approvalStatus, draftReply);
        TempData["Toast"] = $"REPA review #{reviewId} marked {approvalStatus}.";
        return RedirectToAction(nameof(Index));
    }
}
