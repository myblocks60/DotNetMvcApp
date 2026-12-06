using dot_net.Services;
using Microsoft.AspNetCore.Mvc;

namespace dot_net.Controllers;

public class InboxController : CrmControllerBase
{
    private readonly CrmContextService _ctx;
    private readonly OperationsService _data;

    public InboxController(CrmContextService ctx, OperationsService data)
    {
        _ctx = ctx;
        _data = data;
    }

    public async Task<IActionResult> Index(int? id)
    {
        var shell = await LoadShellAsync(_ctx, "inbox", "inbox");
        var model = await _data.GetInboxAsync(shell.SelectedPropertyId, id);
        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> SendMessage(int conversationId, string content)
    {
        await _data.SendAgentMessageAsync(conversationId, content);
        TempData["Toast"] = "Reply sent to conversation.";
        return RedirectToAction(nameof(Index), new { id = conversationId });
    }

    [HttpPost]
    public async Task<IActionResult> UpdateStatus(int conversationId, string status)
    {
        await _data.UpdateConversationStatusAsync(conversationId, status);
        TempData["Toast"] = $"Conversation status changed to {status}.";
        return RedirectToAction(nameof(Index), new { id = conversationId });
    }
}
