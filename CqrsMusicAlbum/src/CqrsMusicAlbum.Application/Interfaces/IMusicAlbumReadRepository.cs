using CqrsMusicAlbum.Domain.Entities;

namespace CqrsMusicAlbum.Application.Interfaces;

public interface IMusicAlbumReadRepository
{
    Task<MusicAlbum?> GetByIdAsync(int id);
    Task<List<MusicAlbum>> GetAllAsync();
}
