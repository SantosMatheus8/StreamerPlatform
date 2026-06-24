using Streamer.Domain.Entities;

namespace Streamer.Domain.Interfaces;

public interface ISubscriptionRepository : IRepository<Subscription>
{
    Task<Subscription?> GetActiveByUserIdAsync(string userId);
}
