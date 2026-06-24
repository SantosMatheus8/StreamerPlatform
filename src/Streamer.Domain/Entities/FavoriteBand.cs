namespace Streamer.Domain.Entities;

public class FavoriteBand
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public int BandId { get; set; }
    public DateTime FavoritedAt { get; set; }

    public Band Band { get; set; } = null!;
}
