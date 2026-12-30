using System.Text.Json;
using Microsoft.Extensions.Caching.Memory;
using SuperWindowsServer.Models.Enquiries;

namespace SuperWindowsServer.Services;

public class EnquiryService : IEnquiryService
{
    private readonly IWebHostEnvironment _env;
    private readonly IMemoryCache _cache;
    private readonly ILogger<EnquiryService> _logger;
    private readonly string _recipientEmail;
    private static readonly SemaphoreSlim FileLock = new(1, 1);

    private const int MaxRequestsPerHour = 5;

    public EnquiryService(IWebHostEnvironment env, IMemoryCache cache, IConfiguration configuration, ILogger<EnquiryService> logger)
    {
        _env = env;
        _cache = cache;
        _logger = logger;
        _recipientEmail = configuration["Enquiry:RecipientEmail"] ?? "sales@celexsa.com";
    }

    public bool IsRateLimited(string ipAddress)
    {
        var key = $"ratelimit:enquiry:{ipAddress}";
        var now = DateTimeOffset.UtcNow;
        var window = _cache.GetOrCreate(key, entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(1);
            return new List<DateTimeOffset>();
        })!;

        lock (window)
        {
            window.RemoveAll(t => now - t > TimeSpan.FromHours(1));
            return window.Count >= MaxRequestsPerHour;
        }
    }

    public async Task<bool> SubmitEnquiryAsync(EnquiryBase enquiry, string ipAddress)
    {
        try
        {
            RecordRequest(ipAddress);

            var appDataDir = Path.Combine(_env.ContentRootPath, "App_Data");
            Directory.CreateDirectory(appDataDir);
            var logPath = Path.Combine(appDataDir, "enquiries.jsonl");

            var submittedAt = DateTimeOffset.UtcNow;
            var pageSource = string.IsNullOrWhiteSpace(enquiry.SourcePage) ? enquiry.RoutingTag : enquiry.SourcePage;
            var record = new
            {
                SubmittedAtUtc = submittedAt,
                IpAddress = ipAddress,
                RecipientEmail = _recipientEmail,
                enquiry.RoutingTag,
                ConsentRecord = $"{(enquiry.Consent ? "yes" : "no")} | {submittedAt:yyyy-MM-dd} | {pageSource}",
                Payload = enquiry
            };

            var line = JsonSerializer.Serialize(record) + Environment.NewLine;

            await FileLock.WaitAsync();
            try
            {
                await File.AppendAllTextAsync(logPath, line);
            }
            finally
            {
                FileLock.Release();
            }

            _logger.LogInformation(
                "Enquiry saved with RoutingTag={RoutingTag} for {Email} to Recipient={Recipient}",
                enquiry.RoutingTag,
                enquiry.Email,
                _recipientEmail);

            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to persist enquiry for RoutingTag={RoutingTag}", enquiry.RoutingTag);
            return false;
        }
    }

    private void RecordRequest(string ipAddress)
    {
        var key = $"ratelimit:enquiry:{ipAddress}";
        var now = DateTimeOffset.UtcNow;
        var window = _cache.GetOrCreate(key, entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(1);
            return new List<DateTimeOffset>();
        })!;

        lock (window)
        {
            window.RemoveAll(t => now - t > TimeSpan.FromHours(1));
            window.Add(now);
        }
    }
}
