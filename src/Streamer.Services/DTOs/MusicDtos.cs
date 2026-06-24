namespace Streamer.Services.DTOs;

public class BandDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
    public bool IsFavorite { get; set; }
    public List<AlbumDto> Albums { get; set; } = new();
}

public class AlbumDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public int ReleaseYear { get; set; }
    public string CoverUrl { get; set; } = string.Empty;
    public int BandId { get; set; }
    public string BandName { get; set; } = string.Empty;
    public List<SongDto> Songs { get; set; } = new();
}

public class SongDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public int DurationSeconds { get; set; }
    public int TrackNumber { get; set; }
    public int AlbumId { get; set; }
    public string AlbumTitle { get; set; } = string.Empty;
    public string BandName { get; set; } = string.Empty;
    public bool IsFavorite { get; set; }
    public string? AudioUrl { get; set; }
}

public class SongUploadDto
{
    public string Title { get; set; } = string.Empty;
    public int DurationSeconds { get; set; }
    public int TrackNumber { get; set; }
    public int AlbumId { get; set; }
}

public class SearchResultDto
{
    public List<BandDto> Bands { get; set; } = new();
    public List<SongDto> Songs { get; set; } = new();
}
