namespace Streamer.Domain.Interfaces;

public interface IUnitOfWork : IDisposable
{
    IBandRepository Bands { get; }
    IAlbumRepository Albums { get; }
    ISongRepository Songs { get; }
    IPlaylistRepository Playlists { get; }
    IRepository<Entities.PlaylistSong> PlaylistSongs { get; }
    IFavoriteSongRepository FavoriteSongs { get; }
    IFavoriteBandRepository FavoriteBands { get; }
    IRepository<Entities.Plan> Plans { get; }
    ISubscriptionRepository Subscriptions { get; }
    IRepository<Entities.Transaction> Transactions { get; }
    IRepository<Entities.Merchant> Merchants { get; }
    IRepository<Entities.Notification> Notifications { get; }
    Task<int> SaveChangesAsync();
}
