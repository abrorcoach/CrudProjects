using MediatR;

namespace CqrsRestaurant.Application.Commands.CreateRestaurant;

public record CreateRestaurantCommand(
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
) : IRequest<int>;