using Streamer.Domain.Entities;

namespace Streamer.Domain.Interfaces;

public interface IFavoriteBandRepository : IRepository<FavoriteBand>
{
    Task<IEnumerable<FavoriteBand>> GetByUserIdWithBandAsync(string userId, string? search = null);
}
