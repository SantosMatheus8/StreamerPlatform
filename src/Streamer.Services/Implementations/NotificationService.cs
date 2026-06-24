using Microsoft.Extensions.Logging;
using Streamer.Domain.Entities;
using Streamer.Domain.Interfaces;
using Streamer.Services.Interfaces;

namespace Streamer.Services.Implementations;

public class NotificationService : INotificationService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<NotificationService> _logger;

    public NotificationService(IUnitOfWork unitOfWork, ILogger<NotificationService> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task NotifyUserAsync(string userId, string message)
    {
        var notification = new Notification
        {
            RecipientId = userId,
            RecipientType = "User",
            Message = message,
            CreatedAt = DateTime.UtcNow,
            IsRead = false
        };

        await _unitOfWork.Notifications.AddAsync(notification);
        await _unitOfWork.SaveChangesAsync();

        _logger.LogInformation("Notification sent to user {UserId}: {Message}", userId, message);
    }

    public async Task NotifyMerchantAsync(int merchantId, string message)
    {
        var notification = new Notification
        {
            RecipientId = merchantId.ToString(),
            RecipientType = "Merchant",
            Message = message,
            CreatedAt = DateTime.UtcNow,
            IsRead = false
        };

        await _unitOfWork.Notifications.AddAsync(notification);
        await _unitOfWork.SaveChangesAsync();

        _logger.LogInformation("Notification sent to merchant {MerchantId}: {Message}", merchantId, message);
    }
}
