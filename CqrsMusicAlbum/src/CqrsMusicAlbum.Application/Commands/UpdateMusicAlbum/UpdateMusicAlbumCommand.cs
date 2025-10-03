using MediatR;

namespace CqrsMusicAlbum.Application.Commands.UpdateMusicAlbum;

public record UpdateMusicAlbumCommand(
    int Id,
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
) : IRequest;
