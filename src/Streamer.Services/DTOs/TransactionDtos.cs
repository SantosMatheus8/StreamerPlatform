namespace Streamer.Services.DTOs;

public class TransactionRequestDto
{
    public int MerchantId { get; set; }
    public decimal Amount { get; set; }
}

public class TransactionResultDto
{
    public int TransactionId { get; set; }
    public bool Approved { get; set; }
    public string Status { get; set; } = string.Empty;
    public string Reason { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public DateTime CreatedAt { get; set; }
}
