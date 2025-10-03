using CqrsMusicAlbum.Application.Dtos;
using CqrsMusicAlbum.Application.Interfaces;
using MediatR;

namespace CqrsMusicAlbum.Application.Queries.GetMusicAlbumById;

public class GetMusicAlbumByIdHandler : IRequestHandler<GetMusicAlbumByIdQuery, MusicAlbumDto>
{
    private readonly IMusicAlbumReadRepository _readRepo;

    public GetMusicAlbumByIdHandler(IMusicAlbumReadRepository readRepo)
    {
        _readRepo = readRepo;
    }

    public async Task<MusicAlbumDto> Handle(GetMusicAlbumByIdQuery request, CancellationToken cancellationToken)
    {
        var album = await _readRepo.GetByIdAsync(request.Id);

        if (album == null)
        {
            throw new Exception($"MusicAlbum with ID {request.Id} not found");
        }

        var albumDto = new MusicAlbumDto
        {
            Id = album.Id,
            Title = album.Title,
            Artist = album.Artist,
            ReleaseDate = album.ReleaseDate,
            Genre = album.Genre,
            Label = album.Label,
            Price = album.Price,
            TracksCount = album.TracksCount,
            Duration = album.Duration,
            Format = album.Format,
            Language = album.Language
        };

        return albumDto;
    }
}