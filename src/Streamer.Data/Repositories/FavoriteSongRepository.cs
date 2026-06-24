using Microsoft.EntityFrameworkCore;
using Streamer.Data.Context;
using Streamer.Domain.Entities;
using Streamer.Domain.Interfaces;

namespace Streamer.Data.Repositories;

public class FavoriteSongRepository : Repository<FavoriteSong>, IFavoriteSongRepository
{
    public FavoriteSongRepository(ApplicationDbContext context) : base(context) { }

    public async Task<IEnumerable<FavoriteSong>> GetByUserIdWithSongAsync(string userId, string? search = null)
    {
        var query = _dbSet
            .AsNoTracking()
            .Include(fs => fs.Song)
                .ThenInclude(s => s.Album)
                    .ThenInclude(a => a.Band)
            .Where(fs => fs.UserId == userId);

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(fs => fs.Song.Title.Contains(search));

        return await query.OrderBy(fs => fs.Song.Title).ToListAsync();
    }
}
