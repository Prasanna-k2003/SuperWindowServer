using Microsoft.AspNetCore.Mvc;
using SuperWindowsServer.Services;

namespace SuperWindowsServer.Controllers;

public class DedicatedServerController : Controller
{
    private readonly PageViewModelFactory _factory;

    public DedicatedServerController(PageViewModelFactory factory)
    {
        _factory = factory;
    }

    [HttpGet("/windows-dedicated-server")]
    public IActionResult Index()
    {
        var vm = _factory.BuildDedicated();
        ViewData["Title"] = vm.Meta.Title;
        ViewData["MetaDescription"] = vm.Meta.Description;
        ViewData["Canonical"] = "https://superwindowsserver.com" + vm.Meta.CanonicalPath;
        ViewData["OgImage"] = "https://superwindowsserver.com" + vm.Meta.OgImage;
        return View(vm);
    }
}
