using CqrsOrder.Application.Dtos;
using MediatR;

namespace CqrsOrder.Application.Queries.GetAllOrders;

public record GetAllOrderQuery() : IRequest<ICollection<OrderDto>>;
