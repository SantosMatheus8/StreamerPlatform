using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Streamer.Services.Interfaces;

namespace Streamer.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class FavoriteController : ControllerBase
{
    private readonly IFavoriteService _favoriteService;

    public FavoriteController(IFavoriteService favoriteService)
    {
        _favoriteService = favoriteService;
    }

    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    [HttpPost("songs/{songId}")]
    public async Task<IActionResult> ToggleFavoriteSong(int songId)
    {
        var isFavorite = await _favoriteService.ToggleFavoriteSongAsync(UserId, songId);
        return Ok(new { IsFavorite = isFavorite });
    }

    [HttpPost("bands/{bandId}")]
    public async Task<IActionResult> ToggleFavoriteBand(int bandId)
    {
        var isFavorite = await _favoriteService.ToggleFavoriteBandAsync(UserId, bandId);
        return Ok(new { IsFavorite = isFavorite });
    }

    [HttpGet("songs")]
    public async Task<IActionResult> GetFavoriteSongs([FromQuery] string? search = null)
    {
        var songs = await _favoriteService.GetFavoriteSongsAsync(UserId, search);
        return Ok(songs);
    }

    [HttpGet("bands")]
    public async Task<IActionResult> GetFavoriteBands([FromQuery] string? search = null)
    {
        var bands = await _favoriteService.GetFavoriteBandsAsync(UserId, search);
        return Ok(bands);
    }
}
