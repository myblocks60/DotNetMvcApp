using dot_net.Services;
using Microsoft.AspNetCore.Mvc;

namespace dot_net.Controllers;

public class AdminController : CrmControllerBase
{
    private readonly CrmContextService _ctx;
    private readonly CrmDataService _data;

    public AdminController(CrmContextService ctx, CrmDataService data)
    {
        _ctx = ctx;
        _data = data;
    }

    public async Task<IActionResult> Index()
    {
        await LoadShellAsync(_ctx, "admin", "admin");
        var model = await _data.GetAdminAsync();
        return View(model);
    }
}
