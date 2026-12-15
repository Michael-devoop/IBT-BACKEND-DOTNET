using System.Threading.Channels;
using AddisEats.Api.Models;

namespace AddisEats.Api.Services.ComplaintServices;

public sealed record ComplaintRaised(int ComplaintId);

public interface IComplaintService
{
    Complaint Create(int orderId, int customerId, string text);
    Complaint? GetById(int id);
}

public sealed class ComplaintService(
    ComplaintStore store,
    Channel<ComplaintRaised> channel,
    ILogger<ComplaintService> logger) : IComplaintService
{
    public Complaint Create(int orderId, int customerId, string text)
    {
        var complaint = store.Add(orderId, customerId, text);
        if (!channel.Writer.TryWrite(new ComplaintRaised(complaint.Id)))
            logger.LogWarning("Complaint {ComplaintId} was stored but could not be queued for classification", complaint.Id);

        return complaint;
    }

    public Complaint? GetById(int id) => store.GetById(id);
}
