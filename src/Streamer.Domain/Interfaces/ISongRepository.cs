using Streamer.Domain.Entities;

namespace Streamer.Domain.Interfaces;

public interface ISongRepository : IRepository<Song>
{
    Task<IEnumerable<Song>> SearchByTitleAsync(string title, int page, int pageSize);
    Task<IEnumerable<Song>> GetByAlbumIdAsync(int albumId);
}
