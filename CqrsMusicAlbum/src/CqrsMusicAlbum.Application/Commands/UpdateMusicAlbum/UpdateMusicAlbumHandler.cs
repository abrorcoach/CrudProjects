using CqrsMusicAlbum.Application.Interfaces;
using CqrsMusicAlbum.Domain.Entities;
using MediatR;

namespace CqrsMusicAlbum.Application.Commands.UpdateMusicAlbum;

public class UpdateMusicAlbumHandler : IRequestHandler<UpdateMusicAlbumCommand>
{
    private readonly IMusicAlbumWriteRepository _writeRepo;

    public UpdateMusicAlbumHandler(IMusicAlbumWriteRepository repo)
    {
        _writeRepo = repo;
    }

    public async Task Handle(UpdateMusicAlbumCommand request, CancellationToken cancellationToken)
    {
        var entity = new MusicAlbum
        {
            Id = request.Id,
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

        await _writeRepo.UpdateAsync(entity);
    }
}
