using System.Collections.Concurrent;
using AddisEats.Api.Models;

namespace AddisEats.Api.Services.ComplaintServices;

public sealed class ComplaintStore
{
    private readonly ConcurrentDictionary<int, Complaint> _complaints = new();
    private int _nextId;

    public Complaint Add(int orderId, int customerId, string text)
    {
        var complaint = new Complaint
        {
            Id = Interlocked.Increment(ref _nextId),
            OrderId = orderId,
            CustomerId = customerId,
            Text = text,
            CreatedAtUtc = DateTime.UtcNow
        };
        _complaints[complaint.Id] = complaint;
        return complaint;
    }

    public Complaint? GetById(int id) => _complaints.GetValueOrDefault(id);

    public void SetClassification(int id, Classification classification)
    {
        if (!_complaints.TryGetValue(id, out var complaint))
            return;

        complaint.Category = classification.Category;
        complaint.Confidence = classification.Confidence;
        complaint.Queue = classification.Category == ComplaintCategory.Other
            ? "General"
            : classification.Category.ToString();
        complaint.IsClassified = true;
    }
}
