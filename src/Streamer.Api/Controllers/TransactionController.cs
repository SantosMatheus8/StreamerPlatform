using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Streamer.Services.DTOs;
using Streamer.Services.Interfaces;

namespace Streamer.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TransactionController : ControllerBase
{
    private readonly ITransactionService _transactionService;

    public TransactionController(ITransactionService transactionService)
    {
        _transactionService = transactionService;
    }

    [HttpPost("authorize")]
    public async Task<IActionResult> Authorize([FromBody] TransactionRequestDto dto)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var result = await _transactionService.AuthorizeTransactionAsync(userId, dto);
        if (!result.Approved) return BadRequest(result);
        return Ok(result);
    }
}
