using SuperWindowsServer.Models;
using SuperWindowsServer.Models.Content;
using SuperWindowsServer.Models.Enquiries;
using SuperWindowsServer.Models.Plans;

namespace SuperWindowsServer.ViewModels;

public abstract class BasePageViewModel
{
    public string PageKey { get; set; } = string.Empty;
    public PageMeta Meta { get; set; } = new();
    public SiteSettings Site { get; set; } = new();
    public HeroModel Hero { get; set; } = new();
    public List<string> TrustStrip { get; set; } = new();
    public List<FaqItem> Faqs { get; set; } = new();
    public CtaBannerModel FinalCta { get; set; } = new();
}

public class VpsPageViewModel : BasePageViewModel
{
    public string BenefitsHeading { get; set; } = string.Empty;
    public string BenefitsSubheading { get; set; } = string.Empty;
    public BenefitsSectionModel BenefitsSection { get; set; } = new();
    public List<FeatureItem> Benefits { get; set; } = new();
    public List<PlanItem> Plans { get; set; } = new();
    public PricingSectionModel Pricing { get; set; } = new();
    public CalculatorSectionModel Calculator { get; set; } = new();
    public CustomQuoteBannerModel CustomBanner { get; set; } = new();
    public List<SpecRow> Specs { get; set; } = new();
    public FeatureTabData FeatureTabs { get; set; } = new();
    public ManagementLevelModel ManagementLevel { get; set; } = new();
    public ManagementTabsModel ManagementTabs { get; set; } = new();
    public HowItWorksModel HowItWorks { get; set; } = new();
    public ComparisonTable Comparison { get; set; } = new();
    public SecurityHighlightModel SecurityBlock { get; set; } = new();
    public SupportMigrationModel SupportMigration { get; set; } = new();
    public EnquirySectionModel EnquirySection { get; set; } = new();
    public VpsEnquiryViewModel Enquiry { get; set; } = new();
}

public class DedicatedPageViewModel : BasePageViewModel
{
    public string BenefitsHeading { get; set; } = string.Empty;
    public string BenefitsSubheading { get; set; } = string.Empty;
    public BenefitsSectionModel BenefitsSection { get; set; } = new();
    public List<FeatureItem> Benefits { get; set; } = new();
    public List<PlanItem> Plans { get; set; } = new();
    public PricingSectionModel Pricing { get; set; } = new();
    public CalculatorSectionModel Calculator { get; set; } = new();
    public CustomQuoteBannerModel CustomBanner { get; set; } = new();
    public List<SpecRow> Specs { get; set; } = new();
    public FeatureTabData FeatureTabs { get; set; } = new();
    public ManagementLevelModel ManagementLevel { get; set; } = new();
    public HowItWorksModel HowItWorks { get; set; } = new();
    public ComparisonTable Comparison { get; set; } = new();
    public SecurityHighlightModel SecurityBlock { get; set; } = new();
    public SupportMigrationModel SupportMigration { get; set; } = new();
    public EnquirySectionModel EnquirySection { get; set; } = new();
    public DedicatedEnquiryViewModel Enquiry { get; set; } = new();
}

public class CloudPageViewModel : BasePageViewModel
{
    public string BenefitsHeading { get; set; } = string.Empty;
    public string BenefitsSubheading { get; set; } = string.Empty;
    public BenefitsSectionModel BenefitsSection { get; set; } = new();
    public List<FeatureItem> Benefits { get; set; } = new();
    public List<PlanItem> Plans { get; set; } = new();
    public PricingSectionModel Pricing { get; set; } = new();
    public CalculatorSectionModel Calculator { get; set; } = new();
    public CustomQuoteBannerModel CustomBanner { get; set; } = new();
    public List<SpecRow> Specs { get; set; } = new();
    public FeatureTabData FeatureTabs { get; set; } = new();
    public ManagementLevelModel ManagementLevel { get; set; } = new();
    public HowItWorksModel HowItWorks { get; set; } = new();
    public ComparisonTable Comparison { get; set; } = new();
    public SecurityHighlightModel SecurityBlock { get; set; } = new();
    public SupportMigrationModel SupportMigration { get; set; } = new();
    public EnquirySectionModel EnquirySection { get; set; } = new();
    public CloudEnquiryViewModel Enquiry { get; set; } = new();
}

public class ManagementPageViewModel : BasePageViewModel
{
    public BenefitsSectionModel BenefitsSection { get; set; } = new();
    public List<SpecRow> Tasks { get; set; } = new();
    public FeatureTabData FeatureTabs { get; set; } = new();
    public ComparisonTable Comparison { get; set; } = new();
    public HowItWorksModel HowItWorks { get; set; } = new();
    public EnquirySectionModel EnquirySection { get; set; } = new();
    public ManagementEnquiryViewModel Enquiry { get; set; } = new();
}

public class MigrationPageViewModel : BasePageViewModel
{
    public BenefitsSectionModel BenefitsSection { get; set; } = new();
    public List<SpecRow> MigrationTypes { get; set; } = new();
    public FeatureTabData FeatureTabs { get; set; } = new();
    public ComparisonTable Comparison { get; set; } = new();
    public HowItWorksModel ProcessSteps { get; set; } = new();
    public EnquirySectionModel EnquirySection { get; set; } = new();
    public MigrationEnquiryViewModel Enquiry { get; set; } = new();
}

public class HomePageViewModel : BasePageViewModel
{
    public List<PlanItem> DedicatedPlans { get; set; } = new();
    public List<PlanItem> CloudPlans { get; set; } = new();
    public CalculatorSectionModel Calculator { get; set; } = new();
    public EnquirySectionModel EnquirySection { get; set; } = new();
    public HomeEnquiryViewModel Enquiry { get; set; } = new();
}

public class ContactPageViewModel : BasePageViewModel
{
    public ContactEnquiryViewModel Enquiry { get; set; } = new();
}
