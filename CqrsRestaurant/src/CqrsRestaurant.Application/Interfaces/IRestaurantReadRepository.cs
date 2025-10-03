using CqrsRestaurant.Domain.Entities;

namespace CqrsRestaurant.Application.Interfaces;

public interface IRestaurantReadRepository
{
    Task<Restaurant?> GetByIdAsync(int id);
    Task<List<Restaurant>> GetAllAsync();
}
