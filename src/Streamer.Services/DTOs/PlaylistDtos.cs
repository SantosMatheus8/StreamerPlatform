using System.ComponentModel.DataAnnotations;

namespace Streamer.Services.DTOs;

public class PlaylistDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public List<SongDto> Songs { get; set; } = new();
}

public class CreatePlaylistDto
{
    [Required, StringLength(200)]
    public string Name { get; set; } = string.Empty;
}

public class AddSongToPlaylistDto
{
    [Required]
    public int SongId { get; set; }
}
