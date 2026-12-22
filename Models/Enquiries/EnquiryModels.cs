using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace SuperWindowsServer.Models.Enquiries;

[AttributeUsage(AttributeTargets.Property)]
public sealed class MustBeTrueAttribute : ValidationAttribute
{
    public override bool IsValid(object? value) => value is true;
}

[AttributeUsage(AttributeTargets.Property)]
public sealed class PhoneDigitsAttribute : ValidationAttribute
{
    private static readonly Regex AllowedCharsRegex = new(@"^[0-9\s+\-()]+$", RegexOptions.Compiled);

    public override bool IsValid(object? value)
    {
        if (value is not string str || string.IsNullOrWhiteSpace(str))
        {
            return false;
        }

        if (!AllowedCharsRegex.IsMatch(str))
        {
            return false;
        }

        var digitCount = str.Count(char.IsDigit);
        return digitCount is >= 7 and <= 15;
    }
}

public abstract class EnquiryBase
{
    [Required(ErrorMessage = "Full name is required.")]
    [StringLength(120)]
    [Display(Name = "Full name")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Work email is required.")]
    [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
    [StringLength(160)]
    [Display(Name = "Work email")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Phone is required.")]
    [PhoneDigits(ErrorMessage = "Phone must contain 7 to 15 digits (spaces, +, - and brackets allowed).")]
    [StringLength(30)]
    [Display(Name = "Phone")]
    public string Phone { get; set; } = string.Empty;

    [StringLength(160)]
    [Display(Name = "Company")]
    public string? Company { get; set; }

    [Display(Name = "Contact and marketing preference")]
    public bool Consent { get; set; } = false;

    [System.Text.Json.Serialization.JsonIgnore]
    public string SourcePage { get; set; } = string.Empty;

    public string RoutingTag { get; set; } = string.Empty;

    public string? Honeypot { get; set; }

    public string FirstName
    {
        get
        {
            var trimmed = FullName.Trim();
            if (string.IsNullOrEmpty(trimmed)) return string.Empty;
            var idx = trimmed.IndexOf(' ');
            return idx > 0 ? trimmed[..idx] : trimmed;
        }
    }
}

public class VpsEnquiryViewModel : EnquiryBase
{
    [Display(Name = "Plan of interest")]
    public string? PlanOfInterest { get; set; }

    [StringLength(500)]
    [Display(Name = "What will you run on the server?")]
    public string? WorkloadType { get; set; }

    [StringLength(2000)]
    [Display(Name = "Message")]
    public string? Notes { get; set; }
}

public class DedicatedEnquiryViewModel : EnquiryBase
{
    [Display(Name = "Plan")]
    public string? Configuration { get; set; }

    [StringLength(500)]
    [Display(Name = "Expected storage and memory needs (optional)")]
    public string? StorageAndMemory { get; set; }

    [StringLength(2000)]
    [Display(Name = "Message")]
    public string? Message { get; set; }
}

public class CloudEnquiryViewModel : EnquiryBase
{
    [Display(Name = "Plan")]
    public string? Plan { get; set; }

    [StringLength(255)]
    [Display(Name = "Your domain name")]
    public string? PrimaryDomain { get; set; }

    [Display(Name = "What does your site run?")]
    public string? SiteRuns { get; set; }

    [StringLength(500)]
    [Display(Name = "Resources needed (memory, processing power, storage)")]
    public string? ResourcesNeeded { get; set; }

    [StringLength(2000)]
    [Display(Name = "Message")]
    public string? Message { get; set; }
}

public class ManagementEnquiryViewModel : EnquiryBase
{
    [Range(1, 1000, ErrorMessage = "Please enter a valid number of servers.")]
    [Display(Name = "Number of servers")]
    public int? ServerCount { get; set; }

    [StringLength(200)]
    [Required(ErrorMessage = "Please select where your server is hosted.")]
    [Display(Name = "Where is your server hosted?")]
    public string? HostedWhere { get; set; }

    [StringLength(120)]
    [Display(Name = "Support level")]
    public string? SupportLevel { get; set; }

    [StringLength(120)]
    [Display(Name = "Windows Server version (if known)")]
    public string? WindowsVersion { get; set; }

    [StringLength(2000)]
    [Display(Name = "What do you need help with?")]
    public string? Notes { get; set; }

    [StringLength(120)]
    [Display(Name = "Preferred callback time")]
    public string? PreferredCallbackTime { get; set; }
}

public class MigrationEnquiryViewModel : EnquiryBase
{
    [StringLength(160)]
    [Display(Name = "Current host or provider")]
    public string? CurrentProvider { get; set; }

    [Required(ErrorMessage = "Please select your current server type.")]
    [StringLength(100)]
    [Display(Name = "Current server type")]
    public string? CurrentServerType { get; set; }

    [Required]
    [StringLength(60)]
    [Display(Name = "Platform")]
    public string Platform { get; set; } = "Windows only";

    [StringLength(40)]
    [Display(Name = "Number of websites")]
    public string? WebsiteCount { get; set; }

    [Required(ErrorMessage = "Please select whether you need email moved.")]
    [StringLength(40)]
    [Display(Name = "Do you also need email moved?")]
    public string? EmailMigrationNeeded { get; set; }

    [Display(Name = "Destination")]
    public string? Destination { get; set; }

    [Display(Name = "What to migrate")]
    public List<string> WhatToMigrate { get; set; } = new();

    [StringLength(100)]
    [Display(Name = "Approx data size")]
    public string? ApproxDataSize { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Preferred date")]
    public DateTime? PreferredDate { get; set; }

    [StringLength(2000)]
    [Display(Name = "Message")]
    public string? Message { get; set; }
}

public class HomeEnquiryViewModel : EnquiryBase
{
    [StringLength(2000)]
    [Display(Name = "Message")]
    public string? Message { get; set; }
}

public class ContactEnquiryViewModel : EnquiryBase
{
    [StringLength(60)]
    [Display(Name = "Plan")]
    public string? Plan { get; set; }

    [StringLength(2000)]
    [Display(Name = "Message")]
    public string? Message { get; set; }
}
