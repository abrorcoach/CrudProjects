using CqrsTicket.Application.Dtos;
using MediatR;

namespace CqrsTicket.Application.Queries.GetTicketById;

public record GetTicketByIdQuery(int Id) : IRequest<TicketDto>;
