using Microsoft.AspNetCore.Mvc;
using SuperWindowsServer.Services;

namespace SuperWindowsServer.Controllers;

public class WindowsVpsController : Controller
{
    private readonly PageViewModelFactory _factory;

    public WindowsVpsController(PageViewModelFactory factory)
    {
        _factory = factory;
    }

    [HttpGet("/windows-vps")]
    public IActionResult Index()
    {
        return RedirectPermanent("/");
    }
}
