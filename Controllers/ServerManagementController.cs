using Microsoft.AspNetCore.Mvc;
using SuperWindowsServer.Services;

namespace SuperWindowsServer.Controllers;

public class ServerManagementController : Controller
{
    private readonly PageViewModelFactory _factory;

    public ServerManagementController(PageViewModelFactory factory)
    {
        _factory = factory;
    }

    [HttpGet("/server-management")]
    public IActionResult Index()
    {
        var vm = _factory.BuildManagement();
        ViewData["Title"] = vm.Meta.Title;
        ViewData["MetaDescription"] = vm.Meta.Description;
        ViewData["Canonical"] = "https://superwindowsserver.com" + vm.Meta.CanonicalPath;
        ViewData["OgImage"] = "https://superwindowsserver.com" + vm.Meta.OgImage;
        return View(vm);
    }
}
