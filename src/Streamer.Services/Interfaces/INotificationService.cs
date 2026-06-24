namespace Streamer.Services.Interfaces;

public interface INotificationService
{
    Task NotifyUserAsync(string userId, string message);
    Task NotifyMerchantAsync(int merchantId, string message);
}
