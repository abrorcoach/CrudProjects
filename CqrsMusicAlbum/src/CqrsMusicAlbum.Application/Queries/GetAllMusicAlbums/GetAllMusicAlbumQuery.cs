using CqrsMusicAlbum.Application.Dtos;
using MediatR;

namespace CqrsMusicAlbum.Application.Queries.GetAllMusicAlbums;

public record GetAllMusicAlbumQuery() : IRequest<ICollection<MusicAlbumDto>>;
