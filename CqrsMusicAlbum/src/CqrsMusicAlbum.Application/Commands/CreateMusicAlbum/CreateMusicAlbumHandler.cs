using CqrsMusicAlbum.Application.Interfaces;
using CqrsMusicAlbum.Domain.Entities;
using MediatR;

namespace CqrsMusicAlbum.Application.Commands.CreateMusicAlbum;

public class CreateMusicAlbumHandler : IRequestHandler<CreateMusicAlbumCommand, int>
{
    private readonly IMusicAlbumWriteRepository _writeRepo;

    public CreateMusicAlbumHandler(IMusicAlbumWriteRepository repo)
    {
        _writeRepo = repo;
    }

    public async Task<int> Handle(CreateMusicAlbumCommand request, CancellationToken cancellationToken)
    {
        var entity = new MusicAlbum
        {
            Title = request.Title,
            Artist = request.Artist,
            ReleaseDate = request.ReleaseDate,
            Genre = request.Genre,
            Label = request.Label,
            Price = request.Price,
            TracksCount = request.TracksCount,
            Duration = request.Duration,
            Format = request.Format,
            Language = request.Language
        };

        var albumId = await _writeRepo.AddAsync(entity);
        return albumId;
    }
}
