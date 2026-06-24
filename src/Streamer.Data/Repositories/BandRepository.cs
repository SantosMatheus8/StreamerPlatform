using Microsoft.EntityFrameworkCore;
using Streamer.Data.Context;
using Streamer.Domain.Entities;
using Streamer.Domain.Interfaces;

namespace Streamer.Data.Repositories;

public class BandRepository : Repository<Band>, IBandRepository
{
    public BandRepository(ApplicationDbContext context) : base(context) { }

    public async Task<IEnumerable<Band>> SearchByNameAsync(string name, int page, int pageSize)
    {
        return await _dbSet
            .AsNoTracking()
            .Where(b => b.Name.Contains(name))
            .OrderBy(b => b.Name)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
    }

    public async Task<Band?> GetWithAlbumsAsync(int id)
    {
        return await _dbSet
            .Include(b => b.Albums)
            .AsNoTracking()
            .FirstOrDefaultAsync(b => b.Id == id);
    }
}
