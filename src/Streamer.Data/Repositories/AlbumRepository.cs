using Microsoft.EntityFrameworkCore;
using Streamer.Data.Context;
using Streamer.Domain.Entities;
using Streamer.Domain.Interfaces;

namespace Streamer.Data.Repositories;

public class AlbumRepository : Repository<Album>, IAlbumRepository
{
    public AlbumRepository(ApplicationDbContext context) : base(context) { }

    public async Task<Album?> GetWithSongsAsync(int id)
    {
        return await _dbSet
            .Include(a => a.Songs)
            .Include(a => a.Band)
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.Id == id);
    }

    public async Task<IEnumerable<Album>> GetByBandIdAsync(int bandId)
    {
        return await _dbSet
            .Where(a => a.BandId == bandId)
            .Include(a => a.Songs)
            .AsNoTracking()
            .ToListAsync();
    }
}
