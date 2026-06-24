using Microsoft.AspNetCore.Mvc;
using Streamer.Services.Interfaces;

namespace Streamer.Web.Controllers;

public class FavoriteController : Controller
{
    private readonly IFavoriteService _favoriteService;

    public FavoriteController(IFavoriteService favoriteService)
    {
        _favoriteService = favoriteService;
    }

    private string? UserId => HttpContext.Session.GetString("UserId");

    public async Task<IActionResult> Songs(string? search = null)
    {
        if (UserId == null) return RedirectToAction("Login", "Account");
        var songs = await _favoriteService.GetFavoriteSongsAsync(UserId, search);
        ViewBag.Search = search;
        return View(songs);
    }

    public async Task<IActionResult> Bands(string? search = null)
    {
        if (UserId == null) return RedirectToAction("Login", "Account");
        var bands = await _favoriteService.GetFavoriteBandsAsync(UserId, search);
        ViewBag.Search = search;
        return View(bands);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleSong(int songId, string? returnUrl)
    {
        if (UserId == null) return RedirectToAction("Login", "Account");
        await _favoriteService.ToggleFavoriteSongAsync(UserId, songId);
        if (!string.IsNullOrEmpty(returnUrl)) return Redirect(returnUrl);
        return RedirectToAction(nameof(Songs));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleBand(int bandId, string? returnUrl)
    {
        if (UserId == null) return RedirectToAction("Login", "Account");
        await _favoriteService.ToggleFavoriteBandAsync(UserId, bandId);
        if (!string.IsNullOrEmpty(returnUrl)) return Redirect(returnUrl);
        return RedirectToAction(nameof(Bands));
    }
}
