using Microsoft.EntityFrameworkCore;
using RestaurantTask.Infrastructure.Persistence;

namespace RestaurantTask.Api.Configurations;

public static class DatabaseConfiguration
{
    public static void ConfigureDb(this WebApplicationBuilder builder)
    {
        var connectionString = builder.Configuration.GetConnectionString("DatabaseConnection");

        builder.Services.AddDbContext<AppDbContext>(options =>
           options.UseNpgsql(connectionString));
    }
}
