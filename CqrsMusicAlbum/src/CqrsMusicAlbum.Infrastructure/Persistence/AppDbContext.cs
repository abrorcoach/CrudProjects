using CqrsMusicAlbum.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CqrsMusicAlbum.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public DbSet<MusicAlbum> MusicAlbums { get; set; }

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {

    }
}
