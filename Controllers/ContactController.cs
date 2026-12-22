using Microsoft.AspNetCore.Mvc;
using SuperWindowsServer.Models.Enquiries;
using SuperWindowsServer.Services;

namespace SuperWindowsServer.Controllers;

public class ContactController : Controller
{
    private readonly PageViewModelFactory _factory;
    private readonly IEnquiryService _enquiryService;

    public ContactController(PageViewModelFactory factory, IEnquiryService enquiryService)
    {
        _factory = factory;
        _enquiryService = enquiryService;
    }

    [HttpGet("/contact")]
    public IActionResult Index()
    {
        var vm = _factory.BuildContact();
        SetSeoViewData(vm.Meta);
        return View(vm);
    }

    [HttpPost("/contact")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index([Bind(Prefix = "Enquiry")] ContactEnquiryViewModel enquiry)
    {
        enquiry.RoutingTag = "Contact";
        enquiry.SourcePage = "/contact";
        const string successMessage = "Thank you. We have received your request and will contact you soon.";
        const string sendErrorMessage = "We could not send your request. Please call +91 7401 6666 33.";

        if (!string.IsNullOrWhiteSpace(enquiry.Honeypot))
        {
            TempData["EnquirySuccess"] = successMessage;
            return Redirect("/contact");
        }

        if (!ModelState.IsValid)
        {
            ViewBag.EnquiryError = "Please check the highlighted fields and try again.";
            var vm = _factory.BuildContact(enquiry);
            SetSeoViewData(vm.Meta);
            return View(vm);
        }

        var ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        if (_enquiryService.IsRateLimited(ip))
        {
            ViewBag.EnquiryError = sendErrorMessage;
            var vm = _factory.BuildContact(enquiry);
            SetSeoViewData(vm.Meta);
            return View(vm);
        }

        var saved = await _enquiryService.SubmitEnquiryAsync(enquiry, ip);
        if (!saved)
        {
            ViewBag.EnquiryError = sendErrorMessage;
            var vm = _factory.BuildContact(enquiry);
            SetSeoViewData(vm.Meta);
            return View(vm);
        }

        TempData["EnquirySuccess"] = successMessage;
        return Redirect("/contact");
    }

    private void SetSeoViewData(Models.PageMeta meta)
    {
        ViewData["Title"] = meta.Title;
        ViewData["MetaDescription"] = meta.Description;
        ViewData["Canonical"] = "https://superwindowsserver.com" + meta.CanonicalPath;
        ViewData["OgImage"] = "https://superwindowsserver.com" + meta.OgImage;
    }
}
