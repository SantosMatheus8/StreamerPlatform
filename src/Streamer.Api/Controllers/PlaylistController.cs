using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Streamer.Services.DTOs;
using Streamer.Services.Interfaces;

namespace Streamer.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PlaylistController : ControllerBase
{
    private readonly IPlaylistService _playlistService;

    public PlaylistController(IPlaylistService playlistService)
    {
        _playlistService = playlistService;
    }

    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    [HttpGet]
    public async Task<IActionResult> GetMyPlaylists()
    {
        var playlists = await _playlistService.GetUserPlaylistsAsync(UserId);
        return Ok(playlists);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetPlaylist(int id)
    {
        var playlist = await _playlistService.GetPlaylistAsync(id, UserId);
        if (playlist == null) return NotFound();
        return Ok(playlist);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreatePlaylistDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        var playlist = await _playlistService.CreatePlaylistAsync(UserId, dto);
        return CreatedAtAction(nameof(GetPlaylist), new { id = playlist.Id }, playlist);
    }

    [HttpPost("{id}/songs")]
    public async Task<IActionResult> AddSong(int id, [FromBody] AddSongToPlaylistDto dto)
    {
        var result = await _playlistService.AddSongToPlaylistAsync(id, dto.SongId, UserId);
        if (!result) return BadRequest("Não foi possível adicionar a música à playlist");
        return Ok();
    }

    [HttpDelete("{id}/songs/{songId}")]
    public async Task<IActionResult> RemoveSong(int id, int songId)
    {
        var result = await _playlistService.RemoveSongFromPlaylistAsync(id, songId, UserId);
        if (!result) return NotFound();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _playlistService.DeletePlaylistAsync(id, UserId);
        if (!result) return NotFound();
        return NoContent();
    }
}
