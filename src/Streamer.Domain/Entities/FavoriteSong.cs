namespace Streamer.Domain.Entities;

public class FavoriteSong
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public int SongId { get; set; }
    public DateTime FavoritedAt { get; set; }

    public Song Song { get; set; } = null!;
}
