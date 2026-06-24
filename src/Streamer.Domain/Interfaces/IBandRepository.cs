using Streamer.Domain.Entities;

namespace Streamer.Domain.Interfaces;

public interface IBandRepository : IRepository<Band>
{
    Task<IEnumerable<Band>> SearchByNameAsync(string name, int page, int pageSize);
    Task<Band?> GetWithAlbumsAsync(int id);
}
