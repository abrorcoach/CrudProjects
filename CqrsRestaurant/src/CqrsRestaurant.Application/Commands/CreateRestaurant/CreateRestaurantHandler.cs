using CqrsRestaurant.Application.Interfaces;
using CqrsRestaurant.Domain.Entities;
using MediatR;

namespace CqrsRestaurant.Application.Commands.CreateRestaurant;

public class CreateRestaurantHandler : IRequestHandler<CreateRestaurantCommand, int>
{
    private readonly IRestaurantWriteRepository _writeRepo;

    public CreateRestaurantHandler(IRestaurantWriteRepository repo)
    {
        _writeRepo = repo;
    }

    public async Task<int> Handle(CreateRestaurantCommand request, CancellationToken cancellationToken)
    {
        var entity = new Restaurant
        {
            Name = request.Name,
            Address = request.Address,
            City = request.City,
            Cuisine = request.Cuisine,
            Rating = request.Rating,
            Phone = request.Phone,
            Email = request.Email,
            OpeningHours = request.OpeningHours,
            MenuItems = request.MenuItems,
            Owner = request.Owner
        };

        var restaurantId = await _writeRepo.AddAsync(entity);
        return restaurantId;
    }
}
