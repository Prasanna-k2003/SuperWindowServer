using System.Text.Json.Serialization;

namespace SuperWindowsServer.Models;

public class PageMeta
{
    [JsonPropertyName("title")]
    public string Title { get; set; } = string.Empty;

    [JsonPropertyName("description")]
    public string Description { get; set; } = string.Empty;

    [JsonPropertyName("canonicalPath")]
    public string CanonicalPath { get; set; } = "/";

    [JsonPropertyName("keywords")]
    public string Keywords { get; set; } = string.Empty;

    [JsonPropertyName("ogImage")]
    public string OgImage { get; set; } = "/img/og-default.svg";
}

public class SiteSettings
{
    [JsonPropertyName("brandName")]
    public string BrandName { get; set; } = "SuperWindowsServer";

    [JsonPropertyName("operator")]
    public string Operator { get; set; } = "CELEXSA";

    [JsonPropertyName("baseUrl")]
    public string BaseUrl { get; set; } = "https://superwindowsserver.com";

    [JsonPropertyName("phone")]
    public string Phone { get; set; } = "+91 7401 6666 33";

    [JsonPropertyName("phoneHref")]
    public string PhoneHref { get; set; } = "tel:+917401666633";

    [JsonPropertyName("footerTagline")]
    public string FooterTagline { get; set; } = string.Empty;

    [JsonPropertyName("footerCopyright")]
    public string FooterCopyright { get; set; } = string.Empty;

    [JsonPropertyName("routingTags")]
    public Dictionary<string, string> RoutingTags { get; set; } = new();

    [JsonPropertyName("navItems")]
    public List<NavItem> NavItems { get; set; } = new();
}

public class NavItem
{
    [JsonPropertyName("label")]
    public string Label { get; set; } = string.Empty;

    [JsonPropertyName("url")]
    public string? Url { get; set; }

    [JsonPropertyName("key")]
    public string Key { get; set; } = string.Empty;

    [JsonPropertyName("children")]
    public List<NavChild>? Children { get; set; }
}

public class NavChild
{
    [JsonPropertyName("label")]
    public string Label { get; set; } = string.Empty;

    [JsonPropertyName("url")]
    public string Url { get; set; } = string.Empty;

    [JsonPropertyName("key")]
    public string Key { get; set; } = string.Empty;
}
