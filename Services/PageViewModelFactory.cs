using SuperWindowsServer.Models.Content;
using SuperWindowsServer.Models.Enquiries;
using SuperWindowsServer.ViewModels;

namespace SuperWindowsServer.Services;

public class PageViewModelFactory
{
    private readonly IContentService _content;

    public PageViewModelFactory(IContentService content)
    {
        _content = content;
    }

    public VpsPageViewModel BuildVps(VpsEnquiryViewModel? enquiry = null)
    {
        var plansData = _content.GetPlans();
        var site = _content.GetSiteSettings();
        var meta = _content.GetPageMeta("vps");
        var sections = _content.GetPageSections("vps");

        sections.Pricing.Plans = plansData.Vps;
        sections.Calculator.Plans = plansData.Vps;
        sections.Cta.Phone = site.Phone;
        sections.Cta.PhoneHref = site.PhoneHref;

        return new VpsPageViewModel
        {
            PageKey = "vps",
            Meta = meta,
            Site = site,
            Hero = sections.Hero,
            TrustStrip = sections.Hero.TrustItems,
            BenefitsSection = sections.Benefits,
            Benefits = sections.Benefits.Items,
            Plans = plansData.Vps,
            Pricing = sections.Pricing,
            Calculator = sections.Calculator,
            CustomBanner = sections.Pricing.CustomBanner,
            ManagementTabs = sections.ManagementTabs,
            FeatureTabs = _content.GetFeatures("vps"),
            Comparison = _content.GetComparison("vps"),
            Faqs = _content.GetFaqs("vps"),
            FinalCta = sections.Cta,
            EnquirySection = sections.Enquiry,
            Enquiry = enquiry ?? new VpsEnquiryViewModel
            {
                RoutingTag = "Windows VPS"
            }
        };
    }

    public DedicatedPageViewModel BuildDedicated(DedicatedEnquiryViewModel? enquiry = null)
    {
        var plansData = _content.GetPlans();
        var site = _content.GetSiteSettings();
        var meta = _content.GetPageMeta("dedicated");
        var sections = _content.GetPageSections("dedicated");

        sections.Pricing.Plans = plansData.Dedicated.Take(3).ToList();
        sections.Calculator.Plans = plansData.Dedicated;
        sections.Cta.Phone = site.Phone;
        sections.Cta.PhoneHref = site.PhoneHref;

        return new DedicatedPageViewModel
        {
            PageKey = "dedicated",
            Meta = meta,
            Site = site,
            Hero = sections.Hero,
            TrustStrip = sections.Hero.TrustItems,
            BenefitsSection = sections.Benefits,
            Benefits = sections.Benefits.Items,
            Plans = plansData.Dedicated,
            Pricing = sections.Pricing,
            Calculator = sections.Calculator,
            CustomBanner = sections.Pricing.CustomBanner,
            FeatureTabs = _content.GetFeatures("dedicated"),
            Comparison = _content.GetComparison("dedicated"),
            HowItWorks = new HowItWorksModel
            {
                Heading = sections.Hero.StepsHeading ?? "How it works",
                Steps = sections.Hero.HeroSteps
            },
            Faqs = _content.GetFaqs("dedicated"),
            FinalCta = sections.Cta,
            EnquirySection = sections.Enquiry,
            Enquiry = enquiry ?? new DedicatedEnquiryViewModel
            {
                RoutingTag = "Windows Dedicated"
            }
        };
    }

    public CloudPageViewModel BuildCloud(CloudEnquiryViewModel? enquiry = null)
    {
        var cloudPlans = _content.GetCloudPlans();
        var site = _content.GetSiteSettings();
        var meta = _content.GetPageMeta("cloud");
        var sections = _content.GetPageSections("cloud");

        sections.Pricing.Plans = cloudPlans;
        sections.Calculator.Plans = cloudPlans;
        sections.Cta.Phone = site.Phone;
        sections.Cta.PhoneHref = site.PhoneHref;

        return new CloudPageViewModel
        {
            PageKey = "cloud",
            Meta = meta,
            Site = site,
            Hero = sections.Hero,
            TrustStrip = sections.Hero.TrustItems,
            BenefitsSection = sections.Benefits,
            Benefits = sections.Benefits.Items,
            Plans = cloudPlans,
            Pricing = sections.Pricing,
            Calculator = sections.Calculator,
            CustomBanner = sections.Pricing.CustomBanner,
            FeatureTabs = _content.GetFeatures("cloud"),
            Comparison = _content.GetComparison("cloud"),
            HowItWorks = new HowItWorksModel
            {
                Heading = sections.Hero.StepsHeading ?? "How it works",
                Steps = sections.Hero.HeroSteps
            },
            Faqs = _content.GetFaqs("cloud"),
            FinalCta = sections.Cta,
            EnquirySection = sections.Enquiry,
            Enquiry = enquiry ?? new CloudEnquiryViewModel
            {
                RoutingTag = "Cloud Servers"
            }
        };
    }

    public ManagementPageViewModel BuildManagement(ManagementEnquiryViewModel? enquiry = null)
    {
        var site = _content.GetSiteSettings();
        var meta = _content.GetPageMeta("management");
        var sections = _content.GetPageSections("management");

        sections.Cta.Phone = site.Phone;
        sections.Cta.PhoneHref = site.PhoneHref;

        return new ManagementPageViewModel
        {
            PageKey = "management",
            Meta = meta,
            Site = site,
            Hero = sections.Hero,
            TrustStrip = sections.Hero.TrustItems,
            BenefitsSection = sections.Benefits,
            FeatureTabs = _content.GetFeatures("management"),
            Comparison = _content.GetComparison("management"),
            HowItWorks = new HowItWorksModel
            {
                Heading = sections.Hero.StepsHeading ?? "How it works",
                Steps = sections.Hero.HeroSteps
            },
            Faqs = _content.GetFaqs("management"),
            FinalCta = sections.Cta,
            EnquirySection = sections.Enquiry,
            Enquiry = enquiry ?? new ManagementEnquiryViewModel
            {
                RoutingTag = "Server Management"
            }
        };
    }

    public MigrationPageViewModel BuildMigration(MigrationEnquiryViewModel? enquiry = null)
    {
        var site = _content.GetSiteSettings();
        var meta = _content.GetPageMeta("migration");
        var sections = _content.GetPageSections("migration");

        sections.Cta.Phone = site.Phone;
        sections.Cta.PhoneHref = site.PhoneHref;

        return new MigrationPageViewModel
        {
            PageKey = "migration",
            Meta = meta,
            Site = site,
            Hero = sections.Hero,
            TrustStrip = sections.Hero.TrustItems,
            BenefitsSection = sections.Benefits,
            FeatureTabs = _content.GetFeatures("migration"),
            Comparison = _content.GetComparison("migration"),
            ProcessSteps = new HowItWorksModel
            {
                Heading = sections.Hero.StepsHeading ?? "Our migration process",
                Steps = sections.Hero.HeroSteps
            },
            Faqs = _content.GetFaqs("migration"),
            FinalCta = sections.Cta,
            EnquirySection = sections.Enquiry,
            Enquiry = enquiry ?? new MigrationEnquiryViewModel
            {
                RoutingTag = "Server Migration"
            }
        };
    }

    public HomePageViewModel BuildHome(HomeEnquiryViewModel? enquiry = null)
    {
        var site = _content.GetSiteSettings();
        var meta = _content.GetPageMeta("home");
        var plansData = _content.GetPlans();
        var cloudPlans = _content.GetCloudPlans();
        var dedicatedSections = _content.GetPageSections("dedicated");

        var homeCalc = new CalculatorSectionModel
        {
            Mode = dedicatedSections.Calculator.Mode,
            Tag = dedicatedSections.Calculator.Tag,
            Heading = "Build your package",
            CpuLabel = dedicatedSections.Calculator.CpuLabel,
            CpuInitialValue = dedicatedSections.Calculator.CpuInitialValue,
            CpuSteps = dedicatedSections.Calculator.CpuSteps,
            CpuTicks = dedicatedSections.Calculator.CpuTicks,
            RamLabel = dedicatedSections.Calculator.RamLabel,
            RamInitialValue = dedicatedSections.Calculator.RamInitialValue,
            RamSteps = dedicatedSections.Calculator.RamSteps,
            RamTicks = dedicatedSections.Calculator.RamTicks,
            DiskLabel = dedicatedSections.Calculator.DiskLabel,
            DiskInitialValue = dedicatedSections.Calculator.DiskInitialValue,
            DiskSteps = dedicatedSections.Calculator.DiskSteps,
            DiskTicks = dedicatedSections.Calculator.DiskTicks,
            EstimateLabel = dedicatedSections.Calculator.EstimateLabel,
            DefaultPlanName = dedicatedSections.Calculator.DefaultPlanName,
            InitialPrice = "USD 140",
            InitialPricePeriod = "/ month",
            InitialIncludes = dedicatedSections.Calculator.InitialIncludes,
            DeployButtonText = "Start With This Plan",
            BaseNote = "Every plan includes one dedicated IP address and monthly bandwidth.",
            Plans = plansData.Dedicated
        };

        return new HomePageViewModel
        {
            PageKey = "home",
            Meta = meta,
            Site = site,
            DedicatedPlans = plansData.Dedicated,
            CloudPlans = cloudPlans,
            Calculator = homeCalc,
            Hero = new HeroModel
            {
                Badge = "Windows Server Infrastructure",
                Headline = "Windows Servers Built for Your Business.",
                HeadlineHighlight = "Built for Your Business.",
                SubHeadline = "Dedicated Windows Servers, with support for cloud resources, management and migration. Available to customers worldwide.",
                ExtraSubLine = "Choose dedicated hardware for full control, or cloud resources that grow with your traffic. Both come with a free dedicated IP address.",
                HeroBadges = new List<string>
                {
                    "Mirrored disks (RAID 1)",
                    "Full administrator access",
                    "30-day money-back guarantee"
                },
                HasBlueGlow = false,
                PrimaryButtonText = "Explore Our Servers",
                PrimaryButtonHref = "/windows-dedicated-server",
                SecondaryButtonText = "View Server Plans",
                SecondaryButtonHref = "#plans",
                VisualVariant = "dedicated",
                TrustItems = new List<string>(),
                StepsHeading = "How it works",
                HeroSteps = new List<StepItem>
                {
                    new() { Title = "Select your server", Description = "Choose dedicated or cloud resources." },
                    new() { Title = "Choose your package", Description = "Pick the hardware that fits." },
                    new() { Title = "Get full administrator access", Description = "Configure and run your apps." }
                }
            },
            Faqs = new List<FaqItem>
            {
                new()
                {
                    Category = "Access",
                    Question = "Do I get full administrator access?",
                    Answer = "Yes. Every server gives you full administrator access to install and configure your own software."
                },
                new()
                {
                    Category = "Scaling",
                    Question = "Can I scale or upgrade later?",
                    Answer = "Yes. You can upgrade your server resources or move to a larger package as your traffic grows."
                },
                new()
                {
                    Category = "Hardware",
                    Question = "What hardware powers the servers?",
                    Answer = "Dedicated servers use Intel Xeon processors with mirrored RAID 1 drives; cloud packages run on dedicated hardware with automatic failover."
                },
                new()
                {
                    Category = "Migration",
                    Question = "Is migration free?",
                    Answer = "Pricing depends on your project; request a quote."
                },
                new()
                {
                    Category = "General",
                    Question = "What is the difference between a dedicated server and a cloud server?",
                    Answer = "A dedicated server is one physical machine rented only to you. A cloud server is built on dedicated hardware, and its resources can be added as your traffic grows."
                },
                new()
                {
                    Category = "General",
                    Question = "Which operating system do your servers run?",
                    Answer = "Our servers run Windows Server. Windows Server is the platform for ASP.NET applications, IIS and Microsoft database software."
                },
                new()
                {
                    Category = "Plans and billing",
                    Question = "Can I host my ASP.NET application on your servers?",
                    Answer = "Yes. Send us your framework and database details, and we will confirm the setup will run before you order."
                },
                new()
                {
                    Category = "General",
                    Question = "Do I get a dedicated IP address?",
                    Answer = "Yes. Dedicated servers include two free IP addresses with every plan. Cloud packages include one free dedicated IP address."
                },
                new()
                {
                    Category = "Support",
                    Question = "What is included in management support?",
                    Answer = "Setup and reinstallation, operating system updates and patches, security checks and investigation of suspected hacking attempts, and network and hardware issue investigation. The exact scope is agreed with you in writing before any work starts."
                },
                new()
                {
                    Category = "Migration",
                    Question = "Can you move my existing website to your servers?",
                    Answer = "Yes. Our server migration service plans, prepares, tests and completes the move with you. You approve the final switch before your domain points to the new server."
                }
            },
            FinalCta = new CtaBannerModel
            {
                Heading = "Build your infrastructure with SuperWindows Server.",
                Description = "Get the right Windows server for your applications and business. Our team will recommend the right setup.",
                PrimaryButtonText = "Chat on WhatsApp",
                PrimaryButtonHref = "https://wa.me/917401666633",
                SecondaryButtonText = "Call +91 7401 6666 33",
                SecondaryButtonHref = site.PhoneHref,
                Phone = site.Phone,
                PhoneHref = site.PhoneHref
            },
            EnquirySection = new EnquirySectionModel
            {
                Tag = "Direct setup",
                Heading = "Get a quote",
                Action = "/enquiry/home",
                SubmitButtonText = "Get a quote"
            },
            Enquiry = enquiry ?? new HomeEnquiryViewModel
            {
                RoutingTag = "Home Enquiry"
            }
        };
    }

    public ContactPageViewModel BuildContact(ContactEnquiryViewModel? enquiry = null)
    {
        var site = _content.GetSiteSettings();
        return new ContactPageViewModel
        {
            PageKey = "contact",
            Site = site,
            Meta = new Models.PageMeta
            {
                Title = "Contact Us - SuperWindowsServer",
                Description = "Get in touch with SuperWindowsServer for dedicated Windows servers, cloud servers or management support.",
                CanonicalPath = "/contact",
                OgImage = "/img/og-default.svg"
            },
            Enquiry = enquiry ?? new ContactEnquiryViewModel
            {
                RoutingTag = "Contact"
            }
        };
    }
}
