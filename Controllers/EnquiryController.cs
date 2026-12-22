using Microsoft.AspNetCore.Mvc;
using SuperWindowsServer.Models.Enquiries;
using SuperWindowsServer.Services;

namespace SuperWindowsServer.Controllers;

public class EnquiryController : Controller
{
    private readonly PageViewModelFactory _factory;
    private readonly IEnquiryService _enquiryService;

    public EnquiryController(PageViewModelFactory factory, IEnquiryService enquiryService)
    {
        _factory = factory;
        _enquiryService = enquiryService;
    }

    [HttpPost("/enquiry/home")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SubmitHome([Bind(Prefix = "Enquiry")] HomeEnquiryViewModel enquiry)
    {
        enquiry.RoutingTag = "Home Enquiry";
        enquiry.SourcePage = "/";
        var successMessage = $"Thank you, {enquiry.FirstName}. We have received your request and will contact you soon.";
        const string sendErrorMessage = "We could not send your request. Please call +91 7401 6666 33.";

        if (!string.IsNullOrWhiteSpace(enquiry.Honeypot))
        {
            TempData["EnquirySuccess"] = successMessage;
            return Redirect("/#enquiry");
        }

        if (!ModelState.IsValid)
        {
            TempData["EnquiryError"] = "Please check the highlighted fields and try again.";
            return Redirect("/#enquiry");
        }

        var ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        if (_enquiryService.IsRateLimited(ip))
        {
            TempData["EnquiryError"] = sendErrorMessage;
            return Redirect("/#enquiry");
        }

        var saved = await _enquiryService.SubmitEnquiryAsync(enquiry, ip);
        if (!saved)
        {
            TempData["EnquiryError"] = sendErrorMessage;
            return Redirect("/#enquiry");
        }

        TempData["EnquirySuccess"] = successMessage;
        return Redirect("/#enquiry");
    }

    [HttpPost("/enquiry/vps")]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> SubmitVps([Bind(Prefix = "Enquiry")] VpsEnquiryViewModel enquiry)
    {
        enquiry.RoutingTag = "Windows VPS";
        enquiry.Consent = true;
        return HandleSubmitAsync(
            enquiry,
            redirectUrl: "/windows-vps#enquiry",
            viewName: "~/Views/WindowsVps/Index.cshtml",
            buildVm: () => _factory.BuildVps(enquiry),
            successMessage: $"Thank you, {enquiry.FirstName}. We have received your request and will contact you soon.",
            sendErrorMessage: "We could not send your request. Please call +91 7401 6666 33.");
    }

    [HttpPost("/enquiry/dedicated")]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> SubmitDedicated([Bind(Prefix = "Enquiry")] DedicatedEnquiryViewModel enquiry)
    {
        enquiry.RoutingTag = "Windows Dedicated";
        var referer = Request.Headers.Referer.ToString();
        var fromRoot = Uri.TryCreate(referer, UriKind.Absolute, out var refUri) && refUri.AbsolutePath == "/";
        enquiry.SourcePage = fromRoot ? "/" : "/windows-dedicated-server";
        return HandleSubmitAsync(
            enquiry,
            redirectUrl: fromRoot ? "/#enquiry" : "/windows-dedicated-server#enquiry",
            viewName: "~/Views/DedicatedServer/Index.cshtml",
            buildVm: () => _factory.BuildDedicated(enquiry),
            successMessage: $"Thank you, {enquiry.FirstName}. We have received your request and will contact you soon.",
            sendErrorMessage: "We could not send your request. Please call +91 7401 6666 33.");
    }

    [HttpPost("/enquiry/cloud")]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> SubmitCloud([Bind(Prefix = "Enquiry")] CloudEnquiryViewModel enquiry)
    {
        enquiry.RoutingTag = "Windows Cloud";
        enquiry.Consent = true;
        return HandleSubmitAsync(
            enquiry,
            redirectUrl: "/cloud-servers#enquiry",
            viewName: "~/Views/CloudHosting/Index.cshtml",
            buildVm: () => _factory.BuildCloud(enquiry),
            successMessage: $"Thank you, {enquiry.FirstName}. We have received your request and will contact you soon.",
            sendErrorMessage: "We could not send your request. Please call +91 7401 6666 33.");
    }

    [HttpPost("/enquiry/management")]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> SubmitManagement([Bind(Prefix = "Enquiry")] ManagementEnquiryViewModel enquiry)
    {
        enquiry.RoutingTag = "Server Management";
        enquiry.SourcePage = "/server-management";
        return HandleSubmitAsync(
            enquiry,
            redirectUrl: "/server-management#enquiry",
            viewName: "~/Views/ServerManagement/Index.cshtml",
            buildVm: () => _factory.BuildManagement(enquiry),
            successMessage: $"Thank you, {enquiry.FirstName}. We have received your request and will contact you soon.",
            sendErrorMessage: "We could not send your request. Please call +91 7401 6666 33.");
    }

    [HttpPost("/enquiry/migration")]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> SubmitMigration([Bind(Prefix = "Enquiry")] MigrationEnquiryViewModel enquiry)
    {
        enquiry.RoutingTag = "Server Migration";
        enquiry.SourcePage = "/server-migration";
        return HandleSubmitAsync(
            enquiry,
            redirectUrl: "/server-migration#enquiry",
            viewName: "~/Views/ServerMigration/Index.cshtml",
            buildVm: () => _factory.BuildMigration(enquiry),
            successMessage: $"Thank you, {enquiry.FirstName}. We have received your request and will contact you soon.",
            sendErrorMessage: "We could not send your request. Please call +91 7401 6666 33.");
    }

    private async Task<IActionResult> HandleSubmitAsync<TViewModel>(
        EnquiryBase enquiry,
        string redirectUrl,
        string viewName,
        Func<TViewModel> buildVm,
        string successMessage,
        string sendErrorMessage) where TViewModel : ViewModels.BasePageViewModel
    {
        if (!string.IsNullOrWhiteSpace(enquiry.Honeypot))
        {
            TempData["EnquirySuccess"] = successMessage;
            return Redirect(redirectUrl);
        }

        if (!ModelState.IsValid)
        {
            ViewBag.EnquiryError = "Please check the highlighted fields and try again.";
            var vm = buildVm();
            SetSeoViewData(vm.Meta);
            return View(viewName, vm);
        }

        var ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        if (_enquiryService.IsRateLimited(ip))
        {
            ViewBag.EnquiryError = sendErrorMessage;
            var vm = buildVm();
            SetSeoViewData(vm.Meta);
            return View(viewName, vm);
        }

        var saved = await _enquiryService.SubmitEnquiryAsync(enquiry, ip);
        if (!saved)
        {
            ViewBag.EnquiryError = sendErrorMessage;
            var vm = buildVm();
            SetSeoViewData(vm.Meta);
            return View(viewName, vm);
        }

        TempData["EnquirySuccess"] = successMessage;
        return Redirect(redirectUrl);
    }

    private void SetSeoViewData(Models.PageMeta meta)
    {
        ViewData["Title"] = meta.Title;
        ViewData["MetaDescription"] = meta.Description;
        ViewData["Canonical"] = "https://superwindowsserver.com" + meta.CanonicalPath;
        ViewData["OgImage"] = "https://superwindowsserver.com" + meta.OgImage;
    }
}
