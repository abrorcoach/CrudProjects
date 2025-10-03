using Microsoft.Extensions.DependencyInjection;
using RestaurantTask.Application.Services;

namespace RestaurantTask.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IRestaurantService, RestaurantService>();

        return services;
    }
}

