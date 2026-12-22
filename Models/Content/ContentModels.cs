using System.Text.Json.Serialization;

namespace SuperWindowsServer.Models.Content;

public class FeatureTabData
{
    [JsonPropertyName("securityTabLabel")]
    public string SecurityTabLabel { get; set; } = string.Empty;

    [JsonPropertyName("securityHeading")]
    public string SecurityHeading { get; set; } = string.Empty;

    [JsonPropertyName("securityItems")]
    public List<FeatureItem> SecurityItems { get; set; } = new();

    [JsonPropertyName("tab1Label")]
    public string Tab1Label { get; set; } = string.Empty;

    [JsonPropertyName("tab1Heading")]
    public string Tab1Heading { get; set; } = string.Empty;

    [JsonPropertyName("tab2Label")]
    public string Tab2Label { get; set; } = string.Empty;

    [JsonPropertyName("tab2Heading")]
    public string Tab2Heading { get; set; } = string.Empty;

    [JsonPropertyName("features")]
    public List<FeatureItem> Features { get; set; } = new();

    [JsonPropertyName("useCases")]
    public List<FeatureItem> UseCases { get; set; } = new();
}

public class FeatureItem
{
    [JsonPropertyName("title")]
    public string Title { get; set; } = string.Empty;

    [JsonPropertyName("description")]
    public string Description { get; set; } = string.Empty;

    [JsonPropertyName("gate")]
    public string? Gate { get; set; }
}

public class FaqItem
{
    [JsonPropertyName("question")]
    public string Question { get; set; } = string.Empty;

    [JsonPropertyName("answer")]
    public string Answer { get; set; } = string.Empty;

    [JsonPropertyName("category")]
    public string Category { get; set; } = "General";

    [JsonPropertyName("linkText")]
    public string? LinkText { get; set; }

    [JsonPropertyName("linkUrl")]
    public string? LinkUrl { get; set; }

    [JsonPropertyName("gate")]
    public string? Gate { get; set; }
}

public class ComparisonTable
{
    [JsonPropertyName("eyebrow")]
    public string Eyebrow { get; set; } = string.Empty;

    [JsonPropertyName("heading")]
    public string Heading { get; set; } = string.Empty;

    [JsonPropertyName("subtitle")]
    public string Subtitle { get; set; } = string.Empty;

    [JsonPropertyName("columns")]
    public List<string> Columns { get; set; } = new();

    [JsonPropertyName("rows")]
    public List<ComparisonRow> Rows { get; set; } = new();

    [JsonPropertyName("actionRow")]
    public List<ComparisonCell> ActionRow { get; set; } = new();

    [JsonPropertyName("note")]
    public string Note { get; set; } = string.Empty;
}

public class ComparisonRow
{
    [JsonPropertyName("label")]
    public string Label { get; set; } = string.Empty;

    [JsonPropertyName("values")]
    public List<ComparisonCell> Values { get; set; } = new();
}

public class ComparisonCell
{
    [JsonPropertyName("text")]
    public string Text { get; set; } = string.Empty;

    [JsonPropertyName("url")]
    public string? Url { get; set; }
}

public class HeroModel
{
    public string Badge { get; set; } = string.Empty;
    public string Headline { get; set; } = string.Empty;
    public string? HeadlineHighlight { get; set; }
    public string SubHeadline { get; set; } = string.Empty;
    public string PrimaryButtonText { get; set; } = string.Empty;
    public string PrimaryButtonHref { get; set; } = string.Empty;
    public string SecondaryButtonText { get; set; } = string.Empty;
    public string SecondaryButtonHref { get; set; } = string.Empty;
    public string? VisualCaption { get; set; }
    public string VisualVariant { get; set; } = "vps";
    public string? StepsHeading { get; set; }
    public List<string> TrustItems { get; set; } = new();
    public List<StepItem> HeroSteps { get; set; } = new();
    public string? ExtraSubLine { get; set; }
    public List<string> HeroBadges { get; set; } = new();
    public bool HasBlueGlow { get; set; }
}

public class ManagementCardModel
{
    public string Tag { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public List<string> Items { get; set; } = new();
    public string ButtonText { get; set; } = string.Empty;
    public string ButtonHref { get; set; } = string.Empty;
    public bool IsFeatured { get; set; }
}

public class ManagementLevelModel
{
    public string Heading { get; set; } = string.Empty;
    public ManagementCardModel SelfManaged { get; set; } = new();
    public ManagementCardModel FullyManaged { get; set; } = new();
}

public class SlaMetricItem
{
    public string Value { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;
}

public class SecurityHighlightModel
{
    public string Heading { get; set; } = string.Empty;
    public string Intro { get; set; } = string.Empty;
    public List<FeatureItem> Cards { get; set; } = new();
    public string SlaEyebrow { get; set; } = string.Empty;
    public string SlaTitle { get; set; } = string.Empty;
    public string SlaDescription { get; set; } = string.Empty;
    public List<SlaMetricItem> Metrics { get; set; } = new();
}

public class SupportMigrationModel
{
    public string Heading { get; set; } = string.Empty;
    public string Intro { get; set; } = string.Empty;
    public string Phone { get; set; } = "+91 7401 6666 33";
    public string PhoneHref { get; set; } = "tel:+917401666633";
    public string MigrationCalloutTitle { get; set; } = string.Empty;
    public string MigrationCalloutText { get; set; } = string.Empty;
    public List<StepItem> Steps { get; set; } = new();
}

public class SpecRow
{
    public string Area { get; set; } = string.Empty;
    public string Detail { get; set; } = string.Empty;
}

public class StepItem
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}

public class HowItWorksModel
{
    public string Heading { get; set; } = string.Empty;
    public List<StepItem> Steps { get; set; } = new();
}

public class CustomQuoteBannerModel
{
    public string Heading { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string ButtonText { get; set; } = string.Empty;
    public string ButtonHref { get; set; } = "#enquiry";
}

public class CtaBannerModel
{
    public string Heading { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string PrimaryButtonText { get; set; } = string.Empty;
    public string PrimaryButtonHref { get; set; } = "#enquiry";
    public string? SecondaryButtonText { get; set; }
    public string? SecondaryButtonHref { get; set; }
    public string Phone { get; set; } = "+91 7401 6666 33";
    public string PhoneHref { get; set; } = "tel:+917401666633";
    public string? WhatsAppMessage { get; set; }
}

public class PageSectionsData
{
    public HeroModel Hero { get; set; } = new();
    public BenefitsSectionModel Benefits { get; set; } = new();
    public PricingSectionModel Pricing { get; set; } = new();
    public CalculatorSectionModel Calculator { get; set; } = new();
    public ManagementTabsModel ManagementTabs { get; set; } = new();
    public CtaBannerModel Cta { get; set; } = new();
    public EnquirySectionModel Enquiry { get; set; } = new();
}

public class BenefitsSectionModel
{
    public string Tag { get; set; } = string.Empty;
    public string Heading { get; set; } = string.Empty;
    public string Subheading { get; set; } = string.Empty;
    public List<FeatureItem> Items { get; set; } = new();
}

public class PricingSectionModel
{
    public string Tag { get; set; } = string.Empty;
    public string Heading { get; set; } = string.Empty;
    public string Intro { get; set; } = string.Empty;
    public string MonthlyLabel { get; set; } = "Monthly";
    public string YearlyLabel { get; set; } = "Yearly";
    public string SaveBadge { get; set; } = "Save 20%";
    public bool ShowBillingToggle { get; set; } = true;
    public List<string> Highlights { get; set; } = new();
    public string HighlightsAriaLabel { get; set; } = string.Empty;
    public string CurrencyNote { get; set; } = string.Empty;
    public CustomQuoteBannerModel CustomBanner { get; set; } = new();
    public List<SuperWindowsServer.Models.Plans.PlanItem> Plans { get; set; } = new();
}

public class CalculatorSectionModel
{
    public string Mode { get; set; } = "vps";
    public string Tag { get; set; } = string.Empty;
    public string Heading { get; set; } = string.Empty;
    public string CpuLabel { get; set; } = string.Empty;
    public string CpuInitialValue { get; set; } = string.Empty;
    public List<int> CpuSteps { get; set; } = new() { 2, 4, 8 };
    public List<string> CpuTicks { get; set; } = new();
    public string RamLabel { get; set; } = string.Empty;
    public string RamInitialValue { get; set; } = string.Empty;
    public List<int> RamSteps { get; set; } = new() { 4, 8, 16, 32 };
    public List<string> RamTicks { get; set; } = new();
    public string DiskLabel { get; set; } = string.Empty;
    public string DiskInitialValue { get; set; } = string.Empty;
    public List<int> DiskSteps { get; set; } = new() { 50, 100, 200, 400 };
    public List<string> DiskTicks { get; set; } = new();
    public string EstimateLabel { get; set; } = string.Empty;
    public string DefaultPlanName { get; set; } = string.Empty;
    public string InitialPrice { get; set; } = string.Empty;
    public string InitialPricePeriod { get; set; } = string.Empty;
    public string InitialIncludes { get; set; } = string.Empty;
    public string DeployButtonText { get; set; } = string.Empty;
    public string BaseNote { get; set; } = string.Empty;
    public List<SuperWindowsServer.Models.Plans.PlanItem> Plans { get; set; } = new();
}

public class ManagementTabsModel
{
    public string ManagementTabLabel { get; set; } = string.Empty;
    public string MigrationTabLabel { get; set; } = string.Empty;
    public string Eyebrow { get; set; } = string.Empty;
    public string Heading { get; set; } = string.Empty;
    public string Subtitle { get; set; } = string.Empty;
    public ManagementCardModel SelfManaged { get; set; } = new();
    public ManagementCardModel FullyManaged { get; set; } = new();
    public MigrationPanelModel Migration { get; set; } = new();
}

public class MigrationPanelModel
{
    public string Tag { get; set; } = string.Empty;
    public string Heading { get; set; } = string.Empty;
    public string Intro { get; set; } = string.Empty;
    public string PhoneHeading { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string PhoneHref { get; set; } = string.Empty;
    public string EmailHeading { get; set; } = string.Empty;
    public string EmailLocation { get; set; } = string.Empty;
    public string EmailHref { get; set; } = string.Empty;
    public string CalloutTitle { get; set; } = string.Empty;
    public string CalloutText { get; set; } = string.Empty;
    public string CalloutButtonText { get; set; } = string.Empty;
    public string CalloutButtonHref { get; set; } = string.Empty;
    public string StepsHeading { get; set; } = string.Empty;
    public List<StepItem> Steps { get; set; } = new();
}

public class EnquirySectionModel
{
    public string Tag { get; set; } = string.Empty;
    public string Heading { get; set; } = string.Empty;
    public string Action { get; set; } = string.Empty;
    public string SubmitButtonText { get; set; } = string.Empty;
    public List<string> PlanOptions { get; set; } = new();
}
