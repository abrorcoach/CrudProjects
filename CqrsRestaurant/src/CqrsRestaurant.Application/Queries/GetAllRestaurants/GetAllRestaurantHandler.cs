using CqrsRestaurant.Application.Dtos;
using CqrsRestaurant.Application.Interfaces;
using MediatR;

namespace CqrsRestaurant.Application.Queries.GetAllRestaurants;

public class GetAllRestaurantHandler : IRequestHandler<GetAllRestaurantQuery, ICollection<RestaurantDto>>
{
    private readonly IRestaurantReadRepository _readRepo;

    public GetAllRestaurantHandler(IRestaurantReadRepository repo)
    {
        _readRepo = repo;
    }

    public async Task<ICollection<RestaurantDto>> Handle(GetAllRestaurantQuery request, CancellationToken cancellationToken)
    {
        var restaurants = await _readRepo.GetAllAsync();
        var restaurantDtos = restaurants.Select(r => new RestaurantDto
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
}
