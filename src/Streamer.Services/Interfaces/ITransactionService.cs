using Streamer.Services.DTOs;

namespace Streamer.Services.Interfaces;

public interface ITransactionService
{
    Task<TransactionResultDto> AuthorizeTransactionAsync(string userId, TransactionRequestDto dto);
}
