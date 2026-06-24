using Streamer.Domain.Entities;
using Streamer.Domain.Enums;
using Streamer.Domain.Interfaces;
using Streamer.Services.DTOs;
using Streamer.Services.Interfaces;

namespace Streamer.Services.Implementations;

public class SubscriptionService : ISubscriptionService
{
    private readonly IUnitOfWork _unitOfWork;

    public SubscriptionService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<PlanDto>> GetPlansAsync()
    {
        var plans = await _unitOfWork.Plans.GetAllAsync();
        return plans.Select(p => new PlanDto
        {
            Id = p.Id,
            Name = p.Name,
            Type = p.Type.ToString(),
            Price = p.Price,
            DurationDays = p.DurationDays,
            Description = p.Description
        });
    }

    public async Task<SubscriptionDto?> GetActiveSubscriptionAsync(string userId)
    {
        var sub = await _unitOfWork.Subscriptions.GetActiveByUserIdAsync(userId);
        if (sub == null) return null;

        return new SubscriptionDto
        {
            Id = sub.Id,
            PlanName = sub.Plan.Name,
            StartDate = sub.StartDate,
            EndDate = sub.EndDate,
            Status = sub.Status.ToString()
        };
    }

    public async Task<SubscriptionDto> SubscribeAsync(string userId, int planId)
    {
        var activeSub = await _unitOfWork.Subscriptions.GetActiveByUserIdAsync(userId);
        if (activeSub != null)
        {
            var existingSub = await _unitOfWork.Subscriptions.GetByIdAsync(activeSub.Id);
            if (existingSub != null)
            {
                existingSub.Status = SubscriptionStatus.Cancelled;
                _unitOfWork.Subscriptions.Update(existingSub);
            }
        }

        var plan = await _unitOfWork.Plans.GetByIdAsync(planId);
        if (plan == null) throw new ArgumentException("Plan not found");

        var durationDays = plan.DurationDays > 0 ? plan.DurationDays : 36500;
        var subscription = new Subscription
        {
            UserId = userId,
            PlanId = planId,
            StartDate = DateTime.UtcNow,
            EndDate = DateTime.UtcNow.AddDays(durationDays),
            Status = SubscriptionStatus.Active
        };

        await _unitOfWork.Subscriptions.AddAsync(subscription);
        await _unitOfWork.SaveChangesAsync();

        return new SubscriptionDto
        {
            Id = subscription.Id,
            PlanName = plan.Name,
            StartDate = subscription.StartDate,
            EndDate = subscription.EndDate,
            Status = subscription.Status.ToString()
        };
    }
}
