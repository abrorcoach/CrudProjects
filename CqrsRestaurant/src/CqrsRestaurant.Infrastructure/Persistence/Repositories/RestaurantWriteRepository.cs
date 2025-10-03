using CqrsRestaurant.Application.Interfaces;
using CqrsRestaurant.Domain.Entities;

namespace CqrsRestaurant.Infrastructure.Persistence.Repositories;

public class RestaurantWriteRepository : IRestaurantWriteRepository
{
    private readonly AppDbContext _appDbContext;

    public RestaurantWriteRepository(AppDbContext appDbContext)
    {
        _appDbContext = appDbContext;
    }

    public async Task<int> AddAsync(Restaurant restaurant)
    {
        await _appDbContext.Restaurants.AddAsync(restaurant);
        await _appDbContext.SaveChangesAsync();
        return restaurant.Id;
    }

    public async Task DeleteAsync(Restaurant restaurant)
    {
        var existingRestaurant = await _appDbContext.Restaurants.FindAsync(restaurant.Id);
        if (existingRestaurant != null)
        {
            _appDbContext.Restaurants.Remove(existingRestaurant);
            await _appDbContext.SaveChangesAsync();
        }
    }

    public async Task UpdateAsync(Restaurant restaurant)
    {
        _appDbContext.Restaurants.Update(restaurant);
        await _appDbContext.SaveChangesAsync();
    }
}
