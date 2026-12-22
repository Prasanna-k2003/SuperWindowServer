using System.Text.Json;
using Microsoft.Extensions.Caching.Memory;
using SuperWindowsServer.Models;
using SuperWindowsServer.Models.Content;
using SuperWindowsServer.Models.Plans;

namespace SuperWindowsServer.Services;

public class ContentService : IContentService
{
    private readonly IWebHostEnvironment _env;
    private readonly IMemoryCache _cache;
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public ContentService(IWebHostEnvironment env, IMemoryCache cache)
    {
        _env = env;
        _cache = cache;
    }

    public PlansData GetPlans() => LoadCached<PlansData>("plans.json");

    public List<PlanItem> GetCloudPlans() => LoadCached<List<PlanItem>>("cloud-plans.json");

    public FeatureTabData GetFeatures(string key)
    {
        var all = LoadCached<Dictionary<string, FeatureTabData>>("features.json");
        return all.TryGetValue(key, out var data)
            ? data
            : throw new InvalidOperationException($"Missing features key '{key}' in features.json");
    }

    public List<FaqItem> GetFaqs(string key)
    {
        var all = LoadCached<Dictionary<string, List<FaqItem>>>("faqs.json");
        return all.TryGetValue(key, out var data)
            ? data
            : throw new InvalidOperationException($"Missing faqs key '{key}' in faqs.json");
    }

    public ComparisonTable GetComparison(string key)
    {
        var all = LoadCached<Dictionary<string, ComparisonTable>>("comparisons.json");
        return all.TryGetValue(key, out var data)
            ? data
            : throw new InvalidOperationException($"Missing comparisons key '{key}' in comparisons.json");
    }

    public PageMeta GetPageMeta(string key)
    {
        var all = GetAllPageMeta();
        return all.TryGetValue(key, out var data)
            ? data
            : throw new InvalidOperationException($"Missing page meta key '{key}' in page-meta.json");
    }

    public Dictionary<string, PageMeta> GetAllPageMeta() =>
        LoadCached<Dictionary<string, PageMeta>>("page-meta.json");

    public SiteSettings GetSiteSettings() => LoadCached<SiteSettings>("site.json");

    public PageSectionsData GetPageSections(string key)
    {
        var all = LoadCached<Dictionary<string, PageSectionsData>>("sections.json");
        return all.TryGetValue(key, out var data)
            ? data
            : throw new InvalidOperationException($"Missing sections key '{key}' in sections.json");
    }

    public void ValidateAllAtStartup()
    {
        var plans = GetPlans();
        if (plans.Vps.Count == 0 || plans.Dedicated.Count == 0 || plans.Cloud.Count == 0)
            throw new InvalidOperationException("plans.json must contain vps, dedicated, and cloud plans.");

        var cloudPlans = GetCloudPlans();
        if (cloudPlans.Count == 0)
            throw new InvalidOperationException("cloud-plans.json must contain cloud plans.");

        _ = LoadCached<Dictionary<string, FeatureTabData>>("features.json");
        _ = LoadCached<Dictionary<string, List<FaqItem>>>("faqs.json");
        _ = LoadCached<Dictionary<string, ComparisonTable>>("comparisons.json");
        _ = LoadCached<Dictionary<string, PageSectionsData>>("sections.json");
        _ = GetAllPageMeta();
        _ = GetSiteSettings();
    }

    private T LoadCached<T>(string fileName)
    {
        var cacheKey = $"content:{fileName}";
        if (_cache.TryGetValue(cacheKey, out T? cached) && cached is not null)
        {
            return cached;
        }

        var path = Path.Combine(_env.ContentRootPath, "Data", fileName);
        if (!File.Exists(path))
        {
            throw new FileNotFoundException($"Required content file not found: {path}", path);
        }

        var json = File.ReadAllText(path);
        var deserialized = JsonSerializer.Deserialize<T>(json, JsonOptions);
        if (deserialized is null)
        {
            throw new InvalidDataException($"Content file '{fileName}' deserialized to null.");
        }

        _cache.Set(cacheKey, deserialized, TimeSpan.FromHours(12));
        return deserialized;
    }
}
