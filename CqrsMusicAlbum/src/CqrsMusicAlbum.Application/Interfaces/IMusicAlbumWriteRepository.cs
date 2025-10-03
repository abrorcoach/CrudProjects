using CqrsMusicAlbum.Domain.Entities;

namespace CqrsMusicAlbum.Application.Interfaces;

public interface IMusicAlbumWriteRepository
{
    Task<int> AddAsync(MusicAlbum musicAlbum);
    Task UpdateAsync(MusicAlbum musicAlbum);
    Task DeleteAsync(MusicAlbum musicAlbum);
}
