using MediatR;

namespace CqrsTicket.Application.Commands.DeleteTicket;

public record DeleteTicketCommand(int Id) : IRequest;
