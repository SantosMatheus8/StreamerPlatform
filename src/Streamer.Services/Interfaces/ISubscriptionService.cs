using Streamer.Services.DTOs;

namespace Streamer.Services.Interfaces;

public interface ISubscriptionService
{
    Task<IEnumerable<PlanDto>> GetPlansAsync();
    Task<SubscriptionDto?> GetActiveSubscriptionAsync(string userId);
    Task<SubscriptionDto> SubscribeAsync(string userId, int planId);
}
