using MediatR;

namespace CqrsRestaurant.Application.Commands.UpdateRestaurant;

public record UpdateRestaurantCommand(
    int Id,
    string Name,
    string Address,
    string City,
    string Cuisine,
    double Rating,
    string Phone,
    string Email,
    string OpeningHours,
    string MenuItems,
    string Owner
) : IRequest;