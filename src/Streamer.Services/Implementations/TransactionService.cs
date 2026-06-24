using Streamer.Domain.Entities;
using Streamer.Domain.Enums;
using Streamer.Domain.Interfaces;
using Streamer.Services.DTOs;
using Streamer.Services.Interfaces;

namespace Streamer.Services.Implementations;

public class TransactionService : ITransactionService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly INotificationService _notificationService;
    private readonly ISubscriptionService _subscriptionService;

    public TransactionService(
        IUnitOfWork unitOfWork,
        INotificationService notificationService,
        ISubscriptionService subscriptionService)
    {
        _unitOfWork = unitOfWork;
        _notificationService = notificationService;
        _subscriptionService = subscriptionService;
    }

    public async Task<TransactionResultDto> AuthorizeTransactionAsync(string userId, TransactionRequestDto dto)
    {
        var transaction = new Transaction
        {
            UserId = userId,
            MerchantId = dto.MerchantId,
            Amount = dto.Amount,
            CreatedAt = DateTime.UtcNow,
            Status = TransactionStatus.Pending
        };

        // Validate merchant exists
        var merchant = await _unitOfWork.Merchants.GetByIdAsync(dto.MerchantId);
        if (merchant == null)
        {
            transaction.Status = TransactionStatus.Denied;
            transaction.DenialReason = "Comerciante não encontrado";
            await _unitOfWork.Transactions.AddAsync(transaction);
            await _unitOfWork.SaveChangesAsync();
            return MapResult(transaction);
        }

        // Validate amount
        if (dto.Amount <= 0)
        {
            transaction.Status = TransactionStatus.Denied;
            transaction.DenialReason = "Valor inválido";
            await _unitOfWork.Transactions.AddAsync(transaction);
            await _unitOfWork.SaveChangesAsync();
            return MapResult(transaction);
        }

        // Check for duplicate: same user, merchant, amount within 2 minutes
        var recentTransactions = await _unitOfWork.Transactions
            .FindAsync(t => t.UserId == userId
                && t.MerchantId == dto.MerchantId
                && t.Amount == dto.Amount
                && t.Status == TransactionStatus.Approved
                && t.CreatedAt > DateTime.UtcNow.AddMinutes(-2));

        if (recentTransactions.Any())
        {
            transaction.Status = TransactionStatus.Denied;
            transaction.DenialReason = "Transação duplicada detectada (mesmo valor para o mesmo comerciante em menos de 2 minutos)";
            await _unitOfWork.Transactions.AddAsync(transaction);
            await _unitOfWork.SaveChangesAsync();
            return MapResult(transaction);
        }

        // Validate active subscription
        var subscription = await _subscriptionService.GetActiveSubscriptionAsync(userId);
        if (subscription == null)
        {
            transaction.Status = TransactionStatus.Denied;
            transaction.DenialReason = "Nenhuma assinatura ativa encontrada";
            await _unitOfWork.Transactions.AddAsync(transaction);
            await _unitOfWork.SaveChangesAsync();
            return MapResult(transaction);
        }

        // Authorize
        transaction.Status = TransactionStatus.Approved;
        await _unitOfWork.Transactions.AddAsync(transaction);
        await _unitOfWork.SaveChangesAsync();

        // Notify both parties
        await _notificationService.NotifyUserAsync(userId,
            $"Transação de R${dto.Amount:F2} aprovada para o comerciante '{merchant.Name}'.");
        await _notificationService.NotifyMerchantAsync(dto.MerchantId,
            $"Pagamento de R${dto.Amount:F2} recebido do usuário {userId}.");

        return MapResult(transaction);
    }

    private static TransactionResultDto MapResult(Transaction t) => new()
    {
        TransactionId = t.Id,
        Approved = t.Status == TransactionStatus.Approved,
        Status = t.Status.ToString(),
        Reason = t.DenialReason,
        Amount = t.Amount,
        CreatedAt = t.CreatedAt
    };
}
