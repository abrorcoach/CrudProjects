using CqrsRestaurant.Application.Dtos;
using CqrsRestaurant.Application.Interfaces;
using MediatR;

namespace CqrsRestaurant.Application.Queries.GetRestaurantById;

public class GetRestaurantByIdHandler : IRequestHandler<GetRestaurantByIdQuery, RestaurantDto>
{
    private readonly IRestaurantReadRepository _readRepo;

    public GetRestaurantByIdHandler(IRestaurantReadRepository readRepo)
    {
        _readRepo = readRepo;
    }

    public async Task<RestaurantDto> Handle(GetRestaurantByIdQuery request, CancellationToken cancellationToken)
    {
        var restaurant = await _readRepo.GetByIdAsync(request.Id);

        if (restaurant == null)
        {
            throw new Exception($"Restaurant with ID {request.Id} not found");
        }

        var restaurantDto = new RestaurantDto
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
}
