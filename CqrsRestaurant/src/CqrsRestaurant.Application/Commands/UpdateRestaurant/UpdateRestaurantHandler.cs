using CqrsRestaurant.Application.Interfaces;
using CqrsRestaurant.Domain.Entities;
using MediatR;

namespace CqrsRestaurant.Application.Commands.UpdateRestaurant;

public class UpdateRestaurantHandler : IRequestHandler<UpdateRestaurantCommand>
{
    private readonly IRestaurantWriteRepository _writeRepo;

    public UpdateRestaurantHandler(IRestaurantWriteRepository repo)
    {
        _writeRepo = repo;
    }

    public async Task Handle(UpdateRestaurantCommand request, CancellationToken cancellationToken)
    {
        var entity = new Restaurant
        {
            Id = request.Id,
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

        await _writeRepo.UpdateAsync(entity);
    }
}
