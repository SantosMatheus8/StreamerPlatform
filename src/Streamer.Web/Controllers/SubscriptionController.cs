using Microsoft.AspNetCore.Mvc;
using Streamer.Services.Interfaces;

namespace Streamer.Web.Controllers;

public class SubscriptionController : Controller
{
    private readonly ISubscriptionService _subscriptionService;
    private readonly ITransactionService _transactionService;

    public SubscriptionController(ISubscriptionService subscriptionService, ITransactionService transactionService)
    {
        _subscriptionService = subscriptionService;
        _transactionService = transactionService;
    }

    private string? UserId => HttpContext.Session.GetString("UserId");

    public async Task<IActionResult> Plans()
    {
        var plans = await _subscriptionService.GetPlansAsync();
        ViewBag.UserId = UserId;

        if (UserId != null)
        {
            var activeSub = await _subscriptionService.GetActiveSubscriptionAsync(UserId);
            ViewBag.ActiveSubscription = activeSub;
        }

        return View(plans);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Subscribe(int planId)
    {
        if (UserId == null) return RedirectToAction("Login", "Account");

        var plans = await _subscriptionService.GetPlansAsync();
        var plan = plans.FirstOrDefault(p => p.Id == planId);

        if (plan != null && plan.Price > 0)
        {
            var txResult = await _transactionService.AuthorizeTransactionAsync(UserId,
                new Services.DTOs.TransactionRequestDto { MerchantId = 1, Amount = plan.Price });

            if (!txResult.Approved)
            {
                TempData["Error"] = $"Falha no pagamento: {txResult.Reason}";
                return RedirectToAction(nameof(Plans));
            }
        }

        await _subscriptionService.SubscribeAsync(UserId, planId);
        TempData["Success"] = "Assinatura ativada com sucesso!";
        return RedirectToAction(nameof(Plans));
    }
}
