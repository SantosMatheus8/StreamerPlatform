namespace Streamer.Domain.Entities;

public class Song
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public int DurationSeconds { get; set; }
    public int TrackNumber { get; set; }
    public int AlbumId { get; set; }
    public string? AudioBlobName { get; set; }
    public string? AudioUrl { get; set; }

    public Album Album { get; set; } = null!;
    public ICollection<PlaylistSong> PlaylistSongs { get; set; } = new List<PlaylistSong>();
    public ICollection<FavoriteSong> FavoriteSongs { get; set; } = new List<FavoriteSong>();
}
