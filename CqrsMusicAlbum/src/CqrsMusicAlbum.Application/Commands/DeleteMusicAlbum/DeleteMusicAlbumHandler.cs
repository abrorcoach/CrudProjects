using CqrsMusicAlbum.Application.Interfaces;
using CqrsMusicAlbum.Domain.Entities;
using MediatR;

namespace CqrsMusicAlbum.Application.Commands.DeleteMusicAlbum;

public class DeleteMusicAlbumHandler : IRequestHandler<DeleteMusicAlbumCommand>
{
    private readonly IMusicAlbumWriteRepository _writeRepo;

    public DeleteMusicAlbumHandler(IMusicAlbumWriteRepository repo)
    {
        _writeRepo = repo;
    }

    public async Task Handle(DeleteMusicAlbumCommand request, CancellationToken cancellationToken)
    {
        var entity = new MusicAlbum { Id = request.Id };
        await _writeRepo.DeleteAsync(entity);
    }
}
