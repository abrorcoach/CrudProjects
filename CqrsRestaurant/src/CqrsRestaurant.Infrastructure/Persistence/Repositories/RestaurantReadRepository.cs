using CqrsRestaurant.Application.Interfaces;
using CqrsRestaurant.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CqrsRestaurant.Infrastructure.Persistence.Repositories;

public class RestaurantReadRepository : IRestaurantReadRepository
{
    private readonly AppDbContext _appDbContext;

    public RestaurantReadRepository(AppDbContext appDbContext)
    {
        _appDbContext = appDbContext;
    }

    public async Task<List<Restaurant>> GetAllAsync()
    {
        var restaurants = await _appDbContext.Restaurants.ToListAsync();
        return restaurants;
    }

    public async Task<Restaurant?> GetByIdAsync(int id)
    {
        var restaurant = await _appDbContext.Restaurants
            .FirstOrDefaultAsync(e => e.Id == id);

        return restaurant;
    }
}
