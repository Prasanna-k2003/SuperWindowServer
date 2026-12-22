using Microsoft.AspNetCore.Mvc;
using SuperWindowsServer.Services;

namespace SuperWindowsServer.Controllers;

public class ServerMigrationController : Controller
{
    private readonly PageViewModelFactory _factory;

    public ServerMigrationController(PageViewModelFactory factory)
    {
        _factory = factory;
    }

    [HttpGet("/server-migration")]
    public IActionResult Index()
    {
        var vm = _factory.BuildMigration();
        ViewData["Title"] = vm.Meta.Title;
        ViewData["MetaDescription"] = vm.Meta.Description;
        ViewData["Canonical"] = "https://superwindowsserver.com" + vm.Meta.CanonicalPath;
        ViewData["OgImage"] = "https://superwindowsserver.com" + vm.Meta.OgImage;
        return View(vm);
    }
}
