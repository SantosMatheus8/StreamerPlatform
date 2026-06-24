using Microsoft.EntityFrameworkCore;
using Streamer.Data.Context;
using Streamer.Domain.Entities;
using Streamer.Domain.Interfaces;

namespace Streamer.Data.Repositories;

public class SongRepository : Repository<Song>, ISongRepository
{
    public SongRepository(ApplicationDbContext context) : base(context) { }

    public async Task<IEnumerable<Song>> SearchByTitleAsync(string title, int page, int pageSize)
    {
        return await _dbSet
            .AsNoTracking()
            .Where(s => s.Title.Contains(title))
            .Include(s => s.Album)
                .ThenInclude(a => a.Band)
            .OrderBy(s => s.Title)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
    }

    public async Task<IEnumerable<Song>> GetByAlbumIdAsync(int albumId)
    {
        return await _dbSet
            .Where(s => s.AlbumId == albumId)
            .OrderBy(s => s.TrackNumber)
            .AsNoTracking()
            .ToListAsync();
    }
}
