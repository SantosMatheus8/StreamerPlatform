using Microsoft.EntityFrameworkCore;
using Streamer.Data.Context;
using Streamer.Domain.Entities;
using Streamer.Domain.Interfaces;

namespace Streamer.Data.Repositories;

public class PlaylistRepository : Repository<Playlist>, IPlaylistRepository
{
    public PlaylistRepository(ApplicationDbContext context) : base(context) { }

    public async Task<IEnumerable<Playlist>> GetByUserIdAsync(string userId)
    {
        return await _dbSet
            .Where(p => p.UserId == userId)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<Playlist?> GetWithSongsAsync(int id)
    {
        return await _dbSet
            .Include(p => p.PlaylistSongs)
                .ThenInclude(ps => ps.Song)
                    .ThenInclude(s => s.Album)
                        .ThenInclude(a => a.Band)
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id);
    }
}
