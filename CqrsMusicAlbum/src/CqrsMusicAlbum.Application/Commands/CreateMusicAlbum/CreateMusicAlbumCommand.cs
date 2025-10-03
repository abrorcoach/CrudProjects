using MediatR;

namespace CqrsMusicAlbum.Application.Commands.CreateMusicAlbum;

public record CreateMusicAlbumCommand(
    string Title,
    string Artist,
    DateTime ReleaseDate,
    string Genre,
    string Label,
    double Price,
    int TracksCount,
    string Duration,
    string Format,
    string Language
) : IRequest<int>;
