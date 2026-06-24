using Microsoft.AspNetCore.Mvc;
using Streamer.Services.Interfaces;
using Streamer.Web.Models;

namespace Streamer.Web.Controllers;

public class MusicController : Controller
{
    private readonly IMusicService _musicService;
    private readonly IFavoriteService _favoriteService;

    public MusicController(IMusicService musicService, IFavoriteService favoriteService)
    {
        _musicService = musicService;
        _favoriteService = favoriteService;
    }

    public async Task<IActionResult> Bands()
    {
        var bands = (await _musicService.GetAllBandsAsync()).ToList();

        var userId = HttpContext.Session.GetString("UserId");
        if (!string.IsNullOrEmpty(userId))
        {
            foreach (var band in bands)
                band.IsFavorite = await _favoriteService.IsBandFavoriteAsync(userId, band.Id);
        }

        return View(bands);
    }

    public async Task<IActionResult> BandDetails(int id)
    {
        var band = await _musicService.GetBandWithAlbumsAsync(id);
        if (band == null) return NotFound();
        return View(band);
    }

    public async Task<IActionResult> AlbumDetails(int id)
    {
        var album = await _musicService.GetAlbumWithSongsAsync(id);
        if (album == null) return NotFound();

        var userId = HttpContext.Session.GetString("UserId");
        if (!string.IsNullOrEmpty(userId))
        {
            foreach (var song in album.Songs)
                song.IsFavorite = await _favoriteService.IsSongFavoriteAsync(userId, song.Id);
        }

        return View(album);
    }

    [HttpGet]
    public async Task<IActionResult> Search(string q, int page = 1, int pageSize = 10)
    {
        var model = new SearchViewModel { Query = q ?? "" };

        if (!string.IsNullOrWhiteSpace(q))
        {
            var results = await _musicService.SearchAsync(q, page, pageSize);
            model.Bands = results.Bands;
            model.Songs = results.Songs;
        }

        return View(model);
    }
}
