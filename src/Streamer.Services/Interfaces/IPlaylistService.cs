using Streamer.Services.DTOs;

namespace Streamer.Services.Interfaces;

public interface IPlaylistService
{
    Task<IEnumerable<PlaylistDto>> GetUserPlaylistsAsync(string userId);
    Task<PlaylistDto?> GetPlaylistAsync(int id, string userId);
    Task<PlaylistDto> CreatePlaylistAsync(string userId, CreatePlaylistDto dto);
    Task<bool> AddSongToPlaylistAsync(int playlistId, int songId, string userId);
    Task<bool> RemoveSongFromPlaylistAsync(int playlistId, int songId, string userId);
    Task<bool> DeletePlaylistAsync(int id, string userId);
}
