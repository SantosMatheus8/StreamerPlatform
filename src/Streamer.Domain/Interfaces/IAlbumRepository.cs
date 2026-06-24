using Streamer.Domain.Entities;

namespace Streamer.Domain.Interfaces;

public interface IAlbumRepository : IRepository<Album>
{
    Task<Album?> GetWithSongsAsync(int id);
    Task<IEnumerable<Album>> GetByBandIdAsync(int bandId);
}
