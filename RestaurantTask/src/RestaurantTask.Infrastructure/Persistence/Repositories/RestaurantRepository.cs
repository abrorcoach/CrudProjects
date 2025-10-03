using Microsoft.EntityFrameworkCore;
using RestaurantTask.Application.Interfaces;
using RestaurantTask.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestaurantTask.Infrastructure.Persistence.Repositories;

public class RestaurantRepository : IRestaurantRepository
{
    private readonly AppDbContext _appDbContext;

    public RestaurantRepository(AppDbContext appDbContext)
    {
        _appDbContext = appDbContext;
    }

    public void Delete(Restaurant restaurant)
    {
        _appDbContext.Restaurants.Remove(restaurant);
    }

    public async Task InsertAsync(Restaurant restaurant)
    {
        await _appDbContext.Restaurants.AddAsync(restaurant);
    }

    public async Task<int> SaveChangesAsync()
    {
        return await _appDbContext.SaveChangesAsync();
    }

    public async Task<ICollection<Restaurant>> SelectAllAsync()
    {
        var res = await _appDbContext.Restaurants.ToListAsync();
        return res;
    }

    public async Task<Restaurant?> SelectByIdAsync(long restaurantId)
    {
        var restaurant = await _appDbContext.Restaurants
            .FirstOrDefaultAsync(e => e.Id == restaurantId);

        return restaurant;
    }

    public void Update(Restaurant restaurant)
    {
        _appDbContext.Restaurants.Update(restaurant);
    }
}
