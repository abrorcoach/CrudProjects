using MediatR;

namespace CqrsEvent.Application.Commands.DeleteEvent;

public record DeleteEventCommand(int Id) : IRequest;
