using RestaurantTask.Application.Dtos;
using RestaurantTask.Application.Interfaces;
using RestaurantTask.Domain.Entities;

namespace RestaurantTask.Application.Services;

public class RestaurantService : IRestaurantService
{
    private readonly IRestaurantRepository _repository;

    public RestaurantService(IRestaurantRepository repository)
    {
        _repository = repository;
    }

    public async Task<int> AddAsync(RestaurantCreateDto restaurantCreateDto)
    {
        var res = new Restaurant
        {
            Name = restaurantCreateDto.Name,
            Address = restaurantCreateDto.Address,
            City = restaurantCreateDto.City,
            Cuisine = restaurantCreateDto.Cuisine,
            Phone = restaurantCreateDto.Phone,
            Email = restaurantCreateDto.Email,
            OpeningHours = restaurantCreateDto.OpeningHours,
            MenuItems = restaurantCreateDto.MenuItems,
            Owner = restaurantCreateDto.Owner,
            Rating = 0
        };

        await _repository.InsertAsync(res);
        await _repository.SaveChangesAsync();
        return res.Id;  
    }

    public async Task DeleteAsync(int restaurantId)
    {
        var res = await _repository.SelectByIdAsync(restaurantId);
        if (res == null)
        {
            throw new Exception($"Restaurant with ID {restaurantId} not found to delete.");
        }

        _repository.Delete(res);
        await _repository.SaveChangesAsync();
    }

    public async Task<ICollection<RestaurantGetDto>> GetAllAsync()
    {
        var restaurants = await _repository.SelectAllAsync();
        var restaurantDtos = restaurants.Select(r => new RestaurantGetDto
        {
            Id = r.Id,
            Name = r.Name,
            Address = r.Address,
            City = r.City,
            Cuisine = r.Cuisine,
            Rating = r.Rating,
            Phone = r.Phone,
            Email = r.Email,
            OpeningHours = r.OpeningHours,
            MenuItems = r.MenuItems,
            Owner = r.Owner
        }).ToList();

        return restaurantDtos;
    }

    public async Task<RestaurantGetDto> GetByIdAsync(int restaurantId)
    {
        var restaurant = await _repository.SelectByIdAsync(restaurantId);
        if (restaurant == null)
        {
            throw new Exception($"Restaurant with ID {restaurantId} not found.");
        }

        var restaurantDto = new RestaurantGetDto
        {
            Id = restaurant.Id,
            Name = restaurant.Name,
            Address = restaurant.Address,
            City = restaurant.City,
            Cuisine = restaurant.Cuisine,
            Rating = restaurant.Rating,
            Phone = restaurant.Phone,
            Email = restaurant.Email,
            OpeningHours = restaurant.OpeningHours,
            MenuItems = restaurant.MenuItems,
            Owner = restaurant.Owner
        };

        return restaurantDto;
    }

    public async Task UpdateAsync(int restaurantId, RestaurantUpdateDto restaurantUpdateDto)
    {
        var restaurant = await _repository.SelectByIdAsync(restaurantId);
        if (restaurant == null)
        {
            throw new Exception($"Restaurant with ID {restaurantId} not found to update");
        }

        restaurant.Name = restaurantUpdateDto.Name;
        restaurant.Address = restaurantUpdateDto.Address;
        restaurant.City = restaurantUpdateDto.City;
        restaurant.Cuisine = restaurantUpdateDto.Cuisine;
        restaurant.Rating = restaurantUpdateDto.Rating;
        restaurant.Phone = restaurantUpdateDto.Phone;
        restaurant.Email = restaurantUpdateDto.Email;
        restaurant.OpeningHours = restaurantUpdateDto.OpeningHours;
        restaurant.MenuItems = restaurantUpdateDto.MenuItems;
        restaurant.Owner = restaurantUpdateDto.Owner;

        _repository.Update(restaurant);
        await _repository.SaveChangesAsync();
    }
}
