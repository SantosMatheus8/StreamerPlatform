using Streamer.Domain.Entities;
using Streamer.Domain.Interfaces;
using Streamer.Services.DTOs;
using Streamer.Services.Interfaces;

namespace Streamer.Services.Implementations;

public class MusicService : IMusicService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IBlobStorageService _blobStorage;

    public MusicService(IUnitOfWork unitOfWork, IBlobStorageService blobStorage)
    {
        _unitOfWork = unitOfWork;
        _blobStorage = blobStorage;
    }

    public async Task<IEnumerable<BandDto>> GetAllBandsAsync()
    {
        var bands = await _unitOfWork.Bands.GetAllAsync();
        return bands.Select(b => new BandDto
        {
            Id = b.Id,
            Name = b.Name,
            Description = b.Description,
            ImageUrl = b.ImageUrl
        });
    }

    public async Task<BandDto?> GetBandWithAlbumsAsync(int id)
    {
        var band = await _unitOfWork.Bands.GetWithAlbumsAsync(id);
        if (band == null) return null;

        return new BandDto
        {
            Id = band.Id,
            Name = band.Name,
            Description = band.Description,
            ImageUrl = band.ImageUrl,
            Albums = band.Albums.Select(a => new AlbumDto
            {
                Id = a.Id,
                Title = a.Title,
                ReleaseYear = a.ReleaseYear,
                CoverUrl = a.CoverUrl,
                BandId = a.BandId,
                BandName = band.Name
            }).ToList()
        };
    }

    public async Task<AlbumDto?> GetAlbumWithSongsAsync(int id)
    {
        var album = await _unitOfWork.Albums.GetWithSongsAsync(id);
        if (album == null) return null;

        return new AlbumDto
        {
            Id = album.Id,
            Title = album.Title,
            ReleaseYear = album.ReleaseYear,
            CoverUrl = album.CoverUrl,
            BandId = album.BandId,
            BandName = album.Band.Name,
            Songs = album.Songs.OrderBy(s => s.TrackNumber).Select(s => new SongDto
            {
                Id = s.Id,
                Title = s.Title,
                DurationSeconds = s.DurationSeconds,
                TrackNumber = s.TrackNumber,
                AlbumId = s.AlbumId,
                AlbumTitle = album.Title,
                BandName = album.Band.Name,
                AudioUrl = s.AudioBlobName != null ? _blobStorage.GetBlobUrl(s.AudioBlobName) : null
            }).ToList()
        };
    }

    public async Task<SearchResultDto> SearchAsync(string query, int page, int pageSize)
    {
        var bands = await _unitOfWork.Bands.SearchByNameAsync(query, page, pageSize);
        var songs = await _unitOfWork.Songs.SearchByTitleAsync(query, page, pageSize);

        return new SearchResultDto
        {
            Bands = bands.Select(b => new BandDto
            {
                Id = b.Id,
                Name = b.Name,
                Description = b.Description,
                ImageUrl = b.ImageUrl
            }).ToList(),
            Songs = songs.Select(s => new SongDto
            {
                Id = s.Id,
                Title = s.Title,
                DurationSeconds = s.DurationSeconds,
                TrackNumber = s.TrackNumber,
                AlbumId = s.AlbumId,
                AlbumTitle = s.Album?.Title ?? "",
                BandName = s.Album?.Band?.Name ?? "",
                AudioUrl = s.AudioBlobName != null ? _blobStorage.GetBlobUrl(s.AudioBlobName) : null
            }).ToList()
        };
    }

    public async Task<IEnumerable<SongDto>> GetSongsByAlbumAsync(int albumId)
    {
        var songs = await _unitOfWork.Songs.GetByAlbumIdAsync(albumId);
        return songs.Select(s => new SongDto
        {
            Id = s.Id,
            Title = s.Title,
            DurationSeconds = s.DurationSeconds,
            TrackNumber = s.TrackNumber,
            AlbumId = s.AlbumId,
            AudioUrl = s.AudioBlobName != null ? _blobStorage.GetBlobUrl(s.AudioBlobName) : null
        });
    }

    public async Task<SongDto> UploadSongAsync(SongUploadDto dto, Stream audioStream, string fileName, string contentType)
    {
        var blobName = await _blobStorage.UploadAsync(audioStream, fileName, contentType);
        var audioUrl = _blobStorage.GetBlobUrl(blobName);

        var song = new Song
        {
            Title = dto.Title,
            DurationSeconds = dto.DurationSeconds,
            TrackNumber = dto.TrackNumber,
            AlbumId = dto.AlbumId,
            AudioBlobName = blobName,
            AudioUrl = audioUrl
        };

        await _unitOfWork.Songs.AddAsync(song);
        await _unitOfWork.SaveChangesAsync();

        return new SongDto
        {
            Id = song.Id,
            Title = song.Title,
            DurationSeconds = song.DurationSeconds,
            TrackNumber = song.TrackNumber,
            AlbumId = song.AlbumId,
            AudioUrl = audioUrl
        };
    }

    public async Task<(Stream stream, string contentType, string fileName)?> StreamSongAsync(int songId)
    {
        var song = await _unitOfWork.Songs.GetByIdAsync(songId);
        if (song?.AudioBlobName == null) return null;

        var stream = await _blobStorage.DownloadAsync(song.AudioBlobName);
        return (stream, "audio/mpeg", song.AudioBlobName);
    }
}
