using CqrsMusicAlbum.Application.Dtos;
using MediatR;

namespace CqrsMusicAlbum.Application.Queries.GetMusicAlbumById;

public record GetMusicAlbumByIdQuery(int Id) : IRequest<MusicAlbumDto>;
