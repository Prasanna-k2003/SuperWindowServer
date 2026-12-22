using SuperWindowsServer.Models;
using SuperWindowsServer.Models.Content;
using SuperWindowsServer.Models.Plans;

namespace SuperWindowsServer.Services;

public interface IContentService
{
    PlansData GetPlans();
    List<PlanItem> GetCloudPlans();
    FeatureTabData GetFeatures(string key);
    List<FaqItem> GetFaqs(string key);
    ComparisonTable GetComparison(string key);
    PageMeta GetPageMeta(string key);
    Dictionary<string, PageMeta> GetAllPageMeta();
    SiteSettings GetSiteSettings();
    PageSectionsData GetPageSections(string key);
}
