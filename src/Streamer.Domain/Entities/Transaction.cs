using Streamer.Domain.Enums;

namespace Streamer.Domain.Entities;

public class Transaction
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public int MerchantId { get; set; }
    public decimal Amount { get; set; }
    public DateTime CreatedAt { get; set; }
    public TransactionStatus Status { get; set; }
    public string DenialReason { get; set; } = string.Empty;

    public Merchant Merchant { get; set; } = null!;
}
