using Streamer.Domain.Entities;
using Streamer.Domain.Interfaces;
using Streamer.Services.DTOs;
using Streamer.Services.Interfaces;

namespace Streamer.Services.Implementations;

public class PlaylistService : IPlaylistService
{
    private readonly IUnitOfWork _unitOfWork;

    public PlaylistService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<PlaylistDto>> GetUserPlaylistsAsync(string userId)
    {
        var playlists = await _unitOfWork.Playlists.GetByUserIdAsync(userId);
        return playlists.Select(p => new PlaylistDto
        {
            Id = p.Id,
            Name = p.Name,
            CreatedAt = p.CreatedAt
        });
    }

    public async Task<PlaylistDto?> GetPlaylistAsync(int id, string userId)
    {
        var playlist = await _unitOfWork.Playlists.GetWithSongsAsync(id);
        if (playlist == null || playlist.UserId != userId) return null;

        return new PlaylistDto
        {
            Id = playlist.Id,
            Name = playlist.Name,
            CreatedAt = playlist.CreatedAt,
            Songs = playlist.PlaylistSongs.OrderBy(ps => ps.Order).Select(ps => new SongDto
            {
                Id = ps.Song.Id,
                Title = ps.Song.Title,
                DurationSeconds = ps.Song.DurationSeconds,
                TrackNumber = ps.Song.TrackNumber,
                AlbumId = ps.Song.AlbumId,
                AlbumTitle = ps.Song.Album?.Title ?? "",
                BandName = ps.Song.Album?.Band?.Name ?? ""
            }).ToList()
        };
    }

    public async Task<PlaylistDto> CreatePlaylistAsync(string userId, CreatePlaylistDto dto)
    {
        var playlist = new Playlist
        {
            Name = dto.Name,
            UserId = userId,
            CreatedAt = DateTime.UtcNow
        };

        await _unitOfWork.Playlists.AddAsync(playlist);
        await _unitOfWork.SaveChangesAsync();

        return new PlaylistDto
        {
            Id = playlist.Id,
            Name = playlist.Name,
            CreatedAt = playlist.CreatedAt
        };
    }

    public async Task<bool> AddSongToPlaylistAsync(int playlistId, int songId, string userId)
    {
        var playlist = await _unitOfWork.Playlists.GetByIdAsync(playlistId);
        if (playlist == null || playlist.UserId != userId) return false;

        var existing = await _unitOfWork.PlaylistSongs
            .FindAsync(ps => ps.PlaylistId == playlistId && ps.SongId == songId);
        if (existing.Any()) return false;

        var playlistSongs = await _unitOfWork.PlaylistSongs
            .FindAsync(ps => ps.PlaylistId == playlistId);
        var maxOrder = playlistSongs.Any() ? playlistSongs.Max(ps => ps.Order) : 0;

        var playlistSong = new PlaylistSong
        {
            PlaylistId = playlistId,
            SongId = songId,
            Order = maxOrder + 1,
            AddedAt = DateTime.UtcNow
        };

        await _unitOfWork.PlaylistSongs.AddAsync(playlistSong);
        await _unitOfWork.SaveChangesAsync();
        return true;
    }

    public async Task<bool> RemoveSongFromPlaylistAsync(int playlistId, int songId, string userId)
    {
        var playlist = await _unitOfWork.Playlists.GetByIdAsync(playlistId);
        if (playlist == null || playlist.UserId != userId) return false;

        var items = await _unitOfWork.PlaylistSongs
            .FindAsync(ps => ps.PlaylistId == playlistId && ps.SongId == songId);
        var item = items.FirstOrDefault();
        if (item == null) return false;

        _unitOfWork.PlaylistSongs.Remove(item);
        await _unitOfWork.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeletePlaylistAsync(int id, string userId)
    {
        var playlist = await _unitOfWork.Playlists.GetByIdAsync(id);
        if (playlist == null || playlist.UserId != userId) return false;

        _unitOfWork.Playlists.Remove(playlist);
        await _unitOfWork.SaveChangesAsync();
        return true;
    }
}
