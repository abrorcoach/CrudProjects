using CqrsMusicAlbum.Application.Interfaces;
using CqrsMusicAlbum.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CqrsMusicAlbum.Infrastructure.Persistence.Repositories;


public class MusicAlbumReadRepository : IMusicAlbumReadRepository
{
    private readonly AppDbContext _appDbContext;

    public MusicAlbumReadRepository(AppDbContext appDbContext)
    {
        _appDbContext = appDbContext;
    }

    public async Task<List<MusicAlbum>> GetAllAsync()
    {
        var albums = await _appDbContext.MusicAlbums.ToListAsync();
        return albums;
    }

    public async Task<MusicAlbum?> GetByIdAsync(int id)
    {
        var album = await _appDbContext.MusicAlbums
            .FirstOrDefaultAsync(e => e.Id == id);

        return album;
    }
}
