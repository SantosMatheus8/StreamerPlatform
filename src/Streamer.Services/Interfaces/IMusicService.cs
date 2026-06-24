using Streamer.Services.DTOs;

namespace Streamer.Services.Interfaces;

public interface IMusicService
{
    Task<IEnumerable<BandDto>> GetAllBandsAsync();
    Task<BandDto?> GetBandWithAlbumsAsync(int id);
    Task<AlbumDto?> GetAlbumWithSongsAsync(int id);
    Task<SearchResultDto> SearchAsync(string query, int page, int pageSize);
    Task<IEnumerable<SongDto>> GetSongsByAlbumAsync(int albumId);
    Task<SongDto> UploadSongAsync(SongUploadDto dto, Stream audioStream, string fileName, string contentType);
    Task<(Stream stream, string contentType, string fileName)?> StreamSongAsync(int songId);
}
