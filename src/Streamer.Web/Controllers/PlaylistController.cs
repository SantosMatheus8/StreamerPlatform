using Microsoft.AspNetCore.Mvc;
using Streamer.Services.DTOs;
using Streamer.Services.Interfaces;
using Streamer.Web.Models;

namespace Streamer.Web.Controllers;

public class PlaylistController : Controller
{
    private readonly IPlaylistService _playlistService;
    private readonly IMusicService _musicService;

    public PlaylistController(IPlaylistService playlistService, IMusicService musicService)
    {
        _playlistService = playlistService;
        _musicService = musicService;
    }

    private string? UserId => HttpContext.Session.GetString("UserId");

    public async Task<IActionResult> Index()
    {
        if (UserId == null) return RedirectToAction("Login", "Account");
        var playlists = await _playlistService.GetUserPlaylistsAsync(UserId);
        return View(playlists);
    }

    public async Task<IActionResult> Details(int id)
    {
        if (UserId == null) return RedirectToAction("Login", "Account");
        var playlist = await _playlistService.GetPlaylistAsync(id, UserId);
        if (playlist == null) return NotFound();
        return View(playlist);
    }

    [HttpGet]
    public IActionResult Create()
    {
        if (UserId == null) return RedirectToAction("Login", "Account");
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreatePlaylistViewModel model)
    {
        if (UserId == null) return RedirectToAction("Login", "Account");
        if (!ModelState.IsValid) return View(model);

        await _playlistService.CreatePlaylistAsync(UserId, new CreatePlaylistDto { Name = model.Name });
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddSong(int playlistId, int songId)
    {
        if (UserId == null) return RedirectToAction("Login", "Account");
        await _playlistService.AddSongToPlaylistAsync(playlistId, songId, UserId);
        return RedirectToAction(nameof(Details), new { id = playlistId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoveSong(int playlistId, int songId)
    {
        if (UserId == null) return RedirectToAction("Login", "Account");
        await _playlistService.RemoveSongFromPlaylistAsync(playlistId, songId, UserId);
        return RedirectToAction(nameof(Details), new { id = playlistId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        if (UserId == null) return RedirectToAction("Login", "Account");
        await _playlistService.DeletePlaylistAsync(id, UserId);
        return RedirectToAction(nameof(Index));
    }
}
