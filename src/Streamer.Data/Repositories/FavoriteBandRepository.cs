using Microsoft.EntityFrameworkCore;
using Streamer.Data.Context;
using Streamer.Domain.Entities;
using Streamer.Domain.Interfaces;

namespace Streamer.Data.Repositories;

public class FavoriteBandRepository : Repository<FavoriteBand>, IFavoriteBandRepository
{
    public FavoriteBandRepository(ApplicationDbContext context) : base(context) { }

    public async Task<IEnumerable<FavoriteBand>> GetByUserIdWithBandAsync(string userId, string? search = null)
    {
        var query = _dbSet
            .AsNoTracking()
            .Include(fb => fb.Band)
            .Where(fb => fb.UserId == userId);

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(fb => fb.Band.Name.Contains(search));

        return await query.OrderBy(fb => fb.Band.Name).ToListAsync();
    }
}
