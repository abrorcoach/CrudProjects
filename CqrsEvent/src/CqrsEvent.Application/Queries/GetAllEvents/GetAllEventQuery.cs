using CqrsEvent.Application.Dtos;
using MediatR;

namespace CqrsEvent.Application.Queries.GetAllEvents;

public record GetAllEventQuery() : IRequest<ICollection<EventDto>>;
