using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using AddisEats.Api.Models;
using AddisEats.Api.Services.AiServices;
using Microsoft.Extensions.Caching.Memory;

namespace AddisEats.Api.Services.ComplaintServices;

public sealed class ComplaintClassificationHandler(
    ComplaintStore store,
    IAiClient aiClient,
    IMemoryCache cache,
    ILogger<ComplaintClassificationHandler> logger) : IComplaintClassificationHandler
{
    private static readonly Regex PhoneNumberPattern = new(@"(?<!\w)\+?\d[\d\s().-]{5,}\d(?!\w)", RegexOptions.Compiled);

    public async Task HandleAsync(ComplaintRaised complaintRaised, CancellationToken ct)
    {
        var complaint = store.GetById(complaintRaised.ComplaintId);
        if (complaint is null)
            return;

        var safeText = PhoneNumberPattern.Replace(complaint.Text, "[REDACTED]");
        logger.LogInformation(
            "Prepared complaint {ComplaintId} for classification; text length before redaction {OriginalLength}, after redaction {RedactedLength}",
            complaint.Id,
            complaint.Text.Length,
            safeText.Length);

        var hash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(safeText)));
        var cacheKey = $"ai:complaint:{hash}";
        if (cache.TryGetValue(cacheKey, out Classification? cached) && cached is not null)
        {
            store.SetClassification(complaint.Id, cached);
            return;
        }

        var result = await aiClient.ClassifyComplaintAsync(safeText, ct);
        if (!result.IsSuccess || result.Value is null)
        {
            logger.LogWarning("Complaint {ComplaintId} remains in the General queue after AI classification failed: {ErrorCode}", complaint.Id, result.Error?.Code);
            return;
        }

        store.SetClassification(complaint.Id, result.Value);
        cache.Set(cacheKey, result.Value, TimeSpan.FromHours(24));
    }
}
