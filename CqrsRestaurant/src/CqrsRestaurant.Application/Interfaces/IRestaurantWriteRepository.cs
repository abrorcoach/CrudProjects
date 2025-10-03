using CqrsRestaurant.Domain.Entities;

namespace CqrsRestaurant.Application.Interfaces;

public interface IRestaurantWriteRepository
{
    Task<int> AddAsync(Restaurant restaurant);
    Task UpdateAsync(Restaurant restaurant);
    Task DeleteAsync(Restaurant restaurant);
}
