using Streamer.Services.DTOs;

namespace Streamer.Services.Interfaces;

public interface IFavoriteService
{
    Task<bool> ToggleFavoriteSongAsync(string userId, int songId);
    Task<bool> ToggleFavoriteBandAsync(string userId, int bandId);
    Task<IEnumerable<SongDto>> GetFavoriteSongsAsync(string userId, string? search = null);
    Task<IEnumerable<BandDto>> GetFavoriteBandsAsync(string userId, string? search = null);
    Task<bool> IsSongFavoriteAsync(string userId, int songId);
    Task<bool> IsBandFavoriteAsync(string userId, int bandId);
}
