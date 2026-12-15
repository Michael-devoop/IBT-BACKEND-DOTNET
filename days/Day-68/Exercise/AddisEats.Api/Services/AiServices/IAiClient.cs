using AddisEats.Api.Common;
using AddisEats.Api.Models;

namespace AddisEats.Api.Services.AiServices;

public interface IAiClient
{
    Task<Result<Classification>> ClassifyComplaintAsync(string text, CancellationToken ct);
}
