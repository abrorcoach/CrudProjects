using CqrsOrder.Application.Dtos;
using MediatR;

namespace CqrsOrder.Application.Queries.GetOrderById;

public record GetOrderByIdQuery(int OrderId) : IRequest<OrderDto>;
