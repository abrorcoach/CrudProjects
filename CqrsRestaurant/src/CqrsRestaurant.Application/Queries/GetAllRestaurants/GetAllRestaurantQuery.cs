using CqrsRestaurant.Application.Dtos;
using MediatR;

namespace CqrsRestaurant.Application.Queries.GetAllRestaurants;

public record GetAllRestaurantQuery() : IRequest<ICollection<RestaurantDto>>;
