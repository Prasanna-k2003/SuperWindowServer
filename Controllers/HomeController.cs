using Microsoft.AspNetCore.Mvc;
using SuperWindowsServer.Services;

namespace SuperWindowsServer.Controllers;

public class HomeController : Controller
{
    private readonly PageViewModelFactory _factory;

    public HomeController(PageViewModelFactory factory)
    {
        _factory = factory;
    }

    [HttpGet("/")]
    public IActionResult Index()
    {
        var vm = _factory.BuildDedicated();
        ViewData["Title"] = vm.Meta.Title;
        ViewData["MetaDescription"] = vm.Meta.Description;
        ViewData["Canonical"] = "https://superwindowsserver.com/";
        ViewData["OgImage"] = "https://superwindowsserver.com" + vm.Meta.OgImage;
        return View("~/Views/DedicatedServer/Index.cshtml", vm);
    }

    [HttpGet("/privacy")]
    public IActionResult Privacy()
    {
        ViewData["Title"] = "Privacy Policy - SuperWindowsServer";
        ViewData["MetaDescription"] = "How CELEXSA Technologies collects, uses and protects the information you share with SuperWindowsServer.";
        ViewData["Canonical"] = "https://superwindowsserver.com/privacy";
        ViewData["OgImage"] = "https://superwindowsserver.com/img/og-default.svg";
        return View();
    }

    [HttpGet("/terms")]
    public IActionResult Terms()
    {
        ViewData["Title"] = "Terms & Conditions - SuperWindowsServer";
        ViewData["MetaDescription"] = "The terms that apply when you order or enquire about our servers.";
        ViewData["Canonical"] = "https://superwindowsserver.com/terms";
        ViewData["OgImage"] = "https://superwindowsserver.com/img/og-default.svg";
        return View();
    }

    [HttpGet("/Home/Error")]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new SuperWindowsServer.Models.ErrorViewModel
        {
            RequestId = System.Diagnostics.Activity.Current?.Id ?? HttpContext.TraceIdentifier
        });
    }
}
