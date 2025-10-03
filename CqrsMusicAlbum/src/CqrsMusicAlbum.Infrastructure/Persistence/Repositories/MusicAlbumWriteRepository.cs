using CqrsMusicAlbum.Application.Interfaces;
using CqrsMusicAlbum.Domain.Entities;

namespace CqrsMusicAlbum.Infrastructure.Persistence.Repositories;


public class MusicAlbumWriteRepository : IMusicAlbumWriteRepository
{
    private readonly AppDbContext _appDbContext;

    public MusicAlbumWriteRepository(AppDbContext appDbContext)
    {
        _appDbContext = appDbContext;
    }

    public async Task<int> AddAsync(MusicAlbum album)
    {
        await _appDbContext.MusicAlbums.AddAsync(album);
        await _appDbContext.SaveChangesAsync();
        return album.Id;
    }

    public async Task DeleteAsync(MusicAlbum album)
    {
        var existingAlbum = await _appDbContext.MusicAlbums.FindAsync(album.Id);
        if (existingAlbum != null)
        {
            _appDbContext.MusicAlbums.Remove(existingAlbum);
            await _appDbContext.SaveChangesAsync();
        }
    }

    public async Task UpdateAsync(MusicAlbum album)
    {
        _appDbContext.MusicAlbums.Update(album);
        await _appDbContext.SaveChangesAsync();
    }
}