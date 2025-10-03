using MediatR;

namespace CqrsMusicAlbum.Application.Commands.DeleteMusicAlbum;

public record DeleteMusicAlbumCommand(int Id) : IRequest;
