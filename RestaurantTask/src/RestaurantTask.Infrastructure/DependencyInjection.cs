using Microsoft.Extensions.DependencyInjection;
using RestaurantTask.Application.Interfaces;
using RestaurantTask.Infrastructure.Persistence.Repositories;

namespace RestaurantTask.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddScoped<IRestaurantRepository, RestaurantRepository>();

        return services;
    }
}
