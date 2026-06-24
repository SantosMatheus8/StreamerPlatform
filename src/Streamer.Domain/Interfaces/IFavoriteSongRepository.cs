using Streamer.Domain.Entities;

namespace Streamer.Domain.Interfaces;

public interface IFavoriteSongRepository : IRepository<FavoriteSong>
{
    Task<IEnumerable<FavoriteSong>> GetByUserIdWithSongAsync(string userId, string? search = null);
}
