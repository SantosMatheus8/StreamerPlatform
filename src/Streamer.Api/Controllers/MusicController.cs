using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Streamer.Services.DTOs;
using Streamer.Services.Interfaces;

namespace Streamer.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MusicController : ControllerBase
{
    private readonly IMusicService _musicService;

    public MusicController(IMusicService musicService)
    {
        _musicService = musicService;
    }

    [HttpGet("bands")]
    public async Task<IActionResult> GetBands()
    {
        var bands = await _musicService.GetAllBandsAsync();
        return Ok(bands);
    }

    [HttpGet("bands/{id}")]
    public async Task<IActionResult> GetBand(int id)
    {
        var band = await _musicService.GetBandWithAlbumsAsync(id);
        if (band == null) return NotFound();
        return Ok(band);
    }

    [HttpGet("albums/{id}")]
    public async Task<IActionResult> GetAlbum(int id)
    {
        var album = await _musicService.GetAlbumWithSongsAsync(id);
        if (album == null) return NotFound();
        return Ok(album);
    }

    [HttpGet("search")]
    public async Task<IActionResult> Search([FromQuery] string q = "", [FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        if (string.IsNullOrWhiteSpace(q)) return BadRequest("O parâmetro de busca 'q' é obrigatório");
        var results = await _musicService.SearchAsync(q, page, pageSize);
        return Ok(results);
    }

    [Authorize]
    [HttpPost("songs/upload")]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> UploadSong(
        [FromForm] SongUploadDto dto,
        IFormFile audioFile)
    {
        if (audioFile == null || audioFile.Length == 0)
            return BadRequest("Arquivo de áudio é obrigatório");

        var allowedTypes = new[] { "audio/mpeg", "audio/mp3", "audio/wav", "audio/ogg" };
        if (!allowedTypes.Contains(audioFile.ContentType))
            return BadRequest("Formato de áudio não suportado. Use MP3, WAV ou OGG.");

        using var stream = audioFile.OpenReadStream();
        var song = await _musicService.UploadSongAsync(dto, stream, audioFile.FileName, audioFile.ContentType);
        return CreatedAtAction(nameof(StreamSong), new { id = song.Id }, song);
    }

    [HttpGet("songs/{id}/stream")]
    public async Task<IActionResult> StreamSong(int id)
    {
        var result = await _musicService.StreamSongAsync(id);
        if (result == null) return NotFound("Música não encontrada ou sem arquivo de áudio");

        var (stream, contentType, fileName) = result.Value;
        return File(stream, contentType, enableRangeProcessing: true);
    }
}
