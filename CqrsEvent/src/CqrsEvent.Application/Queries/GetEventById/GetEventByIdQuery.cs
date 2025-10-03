using CqrsEvent.Application.Dtos;
using MediatR;

namespace CqrsEvent.Application.Queries.GetEventById;

public record GetEventByIdQuery(int Id) : IRequest<EventDto>;
