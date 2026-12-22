using SuperWindowsServer.Models.Enquiries;

namespace SuperWindowsServer.Services;

public interface IEnquiryService
{
    bool IsRateLimited(string ipAddress);
    Task<bool> SubmitEnquiryAsync(EnquiryBase enquiry, string ipAddress);
}
