using AddisEats.Api.Models.Ai;

namespace AddisEats.Api.Services.AiServices;

public interface IAiServices
{
    Task<Classification> ClassifyCompliantAsync(string compliant, CancellationToken cancellationToken);
}