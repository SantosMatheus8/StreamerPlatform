namespace Streamer.Domain.Entities;

public class PlaylistSong
{
    public int PlaylistId { get; set; }
    public int SongId { get; set; }
    public int Order { get; set; }
    public DateTime AddedAt { get; set; }

    public Playlist Playlist { get; set; } = null!;
    public Song Song { get; set; } = null!;
}
