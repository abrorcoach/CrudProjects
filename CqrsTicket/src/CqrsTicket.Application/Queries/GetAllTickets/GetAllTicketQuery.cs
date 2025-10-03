using CqrsTicket.Application.Dtos;
using MediatR;

namespace CqrsTicket.Application.Queries.GetAllTickets;

public record GetAllTicketQuery() : IRequest<ICollection<TicketDto>>;
