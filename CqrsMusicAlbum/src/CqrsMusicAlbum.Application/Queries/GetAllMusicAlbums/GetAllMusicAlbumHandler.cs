using CqrsMusicAlbum.Application.Dtos;
using CqrsMusicAlbum.Application.Interfaces;
using MediatR;

namespace CqrsMusicAlbum.Application.Queries.GetAllMusicAlbums;

public class GetAllMusicAlbumHandler : IRequestHandler<GetAllMusicAlbumQuery, ICollection<MusicAlbumDto>>
{
    private readonly IMusicAlbumReadRepository _readRepo;

    public GetAllMusicAlbumHandler(IMusicAlbumReadRepository repo)
    {
        _readRepo = repo;
    }

    public async Task<ICollection<MusicAlbumDto>> Handle(GetAllMusicAlbumQuery request, CancellationToken cancellationToken)
    {
        var albums = await _readRepo.GetAllAsync();
        var albumDtos = albums.Select(a => new MusicAlbumDto
        {
            Id = a.Id,
            Title = a.Title,
            Artist = a.Artist,
            ReleaseDate = a.ReleaseDate,
            Genre = a.Genre,
            Label = a.Label,
            Price = a.Price,
            TracksCount = a.TracksCount,
            Duration = a.Duration,
            Format = a.Format,
            Language = a.Language
        }).ToList();

        return albumDtos;
    }
}
