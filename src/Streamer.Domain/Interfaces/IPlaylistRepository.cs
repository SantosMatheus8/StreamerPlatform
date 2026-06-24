using Streamer.Domain.Entities;

namespace Streamer.Domain.Interfaces;

public interface IPlaylistRepository : IRepository<Playlist>
{
    Task<IEnumerable<Playlist>> GetByUserIdAsync(string userId);
    Task<Playlist?> GetWithSongsAsync(int id);
}
