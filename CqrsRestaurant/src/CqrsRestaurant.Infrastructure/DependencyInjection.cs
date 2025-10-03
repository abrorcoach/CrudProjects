using CqrsRestaurant.Application.Interfaces;
using CqrsRestaurant.Infrastructure.Persistence;
using CqrsRestaurant.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CqrsRestaurant.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {

        var sqlConnectionString = configuration.GetConnectionString("DatabaseConnection");

        services.AddDbContext<AppDbContext>(options =>
          options.UseNpgsql(sqlConnectionString));

        services.AddScoped<IRestaurantReadRepository, RestaurantReadRepository>();
        services.AddScoped<IRestaurantWriteRepository, RestaurantWriteRepository>();

        return services;
    }
}

