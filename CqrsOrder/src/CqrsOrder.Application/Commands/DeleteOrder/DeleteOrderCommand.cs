using MediatR;

namespace CqrsOrder.Application.Commands.DeleteOrder;

public record DeleteOrderCommand(int OrderId) : IRequest;
