using RestaurantTask.Domain.Entities;

namespace RestaurantTask.Application.Interfaces;

public interface IRestaurantRepository
{
    Task InsertAsync(Restaurant restaurant);
    void Update(Restaurant restaurant);
    void Delete(Restaurant restaurant);
    Task<Restaurant?> SelectByIdAsync(long restaurantId);
    Task<ICollection<Restaurant>> SelectAllAsync();
    Task<int> SaveChangesAsync();
}
