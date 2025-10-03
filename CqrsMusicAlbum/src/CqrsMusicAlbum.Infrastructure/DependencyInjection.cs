using CqrsMusicAlbum.Application.Interfaces;
using CqrsMusicAlbum.Infrastructure.Persistence;
using CqrsMusicAlbum.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CqrsMusicAlbum.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {

        var sqlConnectionString = configuration.GetConnectionString("DatabaseConnection");

        services.AddDbContext<AppDbContext>(options =>
          options.UseNpgsql(sqlConnectionString));

        services.AddScoped<IMusicAlbumReadRepository, MusicAlbumReadRepository>();
        services.AddScoped<IMusicAlbumWriteRepository, MusicAlbumWriteRepository>();

        return services;
    }
}
