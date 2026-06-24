using Streamer.Domain.Enums;

namespace Streamer.Domain.Entities;

public class Subscription
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public int PlanId { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public SubscriptionStatus Status { get; set; }

    public Plan Plan { get; set; } = null!;
}
