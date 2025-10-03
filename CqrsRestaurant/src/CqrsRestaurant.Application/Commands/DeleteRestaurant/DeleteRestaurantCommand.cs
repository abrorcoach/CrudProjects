using MediatR;

namespace CqrsRestaurant.Application.Commands.DeleteRestaurant;

public record DeleteRestaurantCommand(int Id) : IRequest;
