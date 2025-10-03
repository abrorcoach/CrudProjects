using RestaurantTask.Application.Dtos;

namespace RestaurantTask.Application.Services;

public interface IRestaurantService
{
    Task<int> AddAsync(RestaurantCreateDto restaurantCreateDto);
    Task<ICollection<RestaurantGetDto>> GetAllAsync();
    Task<RestaurantGetDto> GetByIdAsync(int restaurantId);
    Task DeleteAsync(int restaurantId);
    Task UpdateAsync(int restaurantId, RestaurantUpdateDto restaurantUpdateDto);
}