using Streamer.Domain.Entities;
using Streamer.Domain.Interfaces;
using Streamer.Services.DTOs;
using Streamer.Services.Interfaces;

namespace Streamer.Services.Implementations;

public class FavoriteService : IFavoriteService
{
    private readonly IUnitOfWork _unitOfWork;

    public FavoriteService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> ToggleFavoriteSongAsync(string userId, int songId)
    {
        var existing = await _unitOfWork.FavoriteSongs
            .FindAsync(f => f.UserId == userId && f.SongId == songId);
        var fav = existing.FirstOrDefault();

        if (fav != null)
        {
            _unitOfWork.FavoriteSongs.Remove(fav);
            await _unitOfWork.SaveChangesAsync();
            return false;
        }

        await _unitOfWork.FavoriteSongs.AddAsync(new FavoriteSong
        {
            UserId = userId,
            SongId = songId,
            FavoritedAt = DateTime.UtcNow
        });
        await _unitOfWork.SaveChangesAsync();
        return true;
    }

    public async Task<bool> ToggleFavoriteBandAsync(string userId, int bandId)
    {
        var existing = await _unitOfWork.FavoriteBands
            .FindAsync(f => f.UserId == userId && f.BandId == bandId);
        var fav = existing.FirstOrDefault();

        if (fav != null)
        {
            _unitOfWork.FavoriteBands.Remove(fav);
            await _unitOfWork.SaveChangesAsync();
            return false;
        }

        await _unitOfWork.FavoriteBands.AddAsync(new FavoriteBand
        {
            UserId = userId,
            BandId = bandId,
            FavoritedAt = DateTime.UtcNow
        });
        await _unitOfWork.SaveChangesAsync();
        return true;
    }

    public async Task<IEnumerable<SongDto>> GetFavoriteSongsAsync(string userId, string? search = null)
    {
        var favorites = await _unitOfWork.FavoriteSongs.GetByUserIdWithSongAsync(userId, search);

        return favorites.Select(f => new SongDto
        {
            Id = f.Song.Id,
            Title = f.Song.Title,
            DurationSeconds = f.Song.DurationSeconds,
            TrackNumber = f.Song.TrackNumber,
            AlbumId = f.Song.AlbumId,
            AlbumTitle = f.Song.Album?.Title ?? "",
            BandName = f.Song.Album?.Band?.Name ?? "",
            IsFavorite = true
        });
    }

    public async Task<IEnumerable<BandDto>> GetFavoriteBandsAsync(string userId, string? search = null)
    {
        var favorites = await _unitOfWork.FavoriteBands.GetByUserIdWithBandAsync(userId, search);

        return favorites.Select(f => new BandDto
        {
            Id = f.Band.Id,
            Name = f.Band.Name,
            Description = f.Band.Description,
            ImageUrl = f.Band.ImageUrl
        });
    }

    public async Task<bool> IsSongFavoriteAsync(string userId, int songId)
    {
        var existing = await _unitOfWork.FavoriteSongs
            .FindAsync(f => f.UserId == userId && f.SongId == songId);
        return existing.Any();
    }

    public async Task<bool> IsBandFavoriteAsync(string userId, int bandId)
    {
        var existing = await _unitOfWork.FavoriteBands
            .FindAsync(f => f.UserId == userId && f.BandId == bandId);
        return existing.Any();
    }
}
