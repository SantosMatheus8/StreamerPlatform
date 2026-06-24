namespace Streamer.Domain.Entities;

public class Band
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;

    public ICollection<Album> Albums { get; set; } = new List<Album>();
    public ICollection<FavoriteBand> FavoriteBands { get; set; } = new List<FavoriteBand>();
}
