using AddisEats.Api.Common;
using AddisEats.Api.Models;

namespace AddisEats.Api.Services.AiServices;

public sealed class DisabledAiClient : IAiClient
{
    public Task<Result<Classification>> ClassifyComplaintAsync(string text, CancellationToken ct)
        => Task.FromResult(Result<Classification>.Ok(new Classification(ComplaintCategory.Other, 0)));
}
