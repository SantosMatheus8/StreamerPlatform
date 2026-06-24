using Streamer.Data.Context;
using Streamer.Domain.Entities;
using Streamer.Domain.Interfaces;

namespace Streamer.Data.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _context;

    public UnitOfWork(ApplicationDbContext context)
    {
        _context = context;
        Bands = new BandRepository(context);
        Albums = new AlbumRepository(context);
        Songs = new SongRepository(context);
        Playlists = new PlaylistRepository(context);
        PlaylistSongs = new Repository<PlaylistSong>(context);
        FavoriteSongs = new FavoriteSongRepository(context);
        FavoriteBands = new FavoriteBandRepository(context);
        Plans = new Repository<Plan>(context);
        Subscriptions = new SubscriptionRepository(context);
        Transactions = new Repository<Transaction>(context);
        Merchants = new Repository<Merchant>(context);
        Notifications = new Repository<Notification>(context);
    }

    public IBandRepository Bands { get; }
    public IAlbumRepository Albums { get; }
    public ISongRepository Songs { get; }
    public IPlaylistRepository Playlists { get; }
    public IRepository<PlaylistSong> PlaylistSongs { get; }
    public IFavoriteSongRepository FavoriteSongs { get; }
    public IFavoriteBandRepository FavoriteBands { get; }
    public IRepository<Plan> Plans { get; }
    public ISubscriptionRepository Subscriptions { get; }
    public IRepository<Transaction> Transactions { get; }
    public IRepository<Merchant> Merchants { get; }
    public IRepository<Notification> Notifications { get; }

    public async Task<int> SaveChangesAsync()
        => await _context.SaveChangesAsync();

    public void Dispose()
        => _context.Dispose();
}
