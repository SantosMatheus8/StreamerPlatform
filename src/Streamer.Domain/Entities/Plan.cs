using Streamer.Domain.Enums;

namespace Streamer.Domain.Entities;

public class Plan
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public PlanType Type { get; set; }
    public decimal Price { get; set; }
    public int DurationDays { get; set; }
    public string Description { get; set; } = string.Empty;

    public ICollection<Subscription> Subscriptions { get; set; } = new List<Subscription>();
}
