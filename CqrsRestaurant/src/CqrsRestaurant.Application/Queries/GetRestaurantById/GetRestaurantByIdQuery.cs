using CqrsRestaurant.Application.Dtos;
using MediatR;

namespace CqrsRestaurant.Application.Queries.GetRestaurantById;

public record GetRestaurantByIdQuery(int Id) : IRequest<RestaurantDto>;
