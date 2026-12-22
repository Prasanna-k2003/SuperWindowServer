using Microsoft.AspNetCore.Mvc;
using SuperWindowsServer.Services;

namespace SuperWindowsServer.Controllers;

public class CloudHostingController : Controller
{
    private readonly PageViewModelFactory _factory;

    public CloudHostingController(PageViewModelFactory factory)
    {
        _factory = factory;
    }

    [HttpGet("/cloud-servers")]
    public IActionResult Index()
    {
        var vm = _factory.BuildCloud();
        ViewData["Title"] = vm.Meta.Title;
        ViewData["MetaDescription"] = vm.Meta.Description;
        ViewData["Canonical"] = "https://superwindowsserver.com" + vm.Meta.CanonicalPath;
        ViewData["OgImage"] = "https://superwindowsserver.com" + vm.Meta.OgImage;
        return View(vm);
    }
}
