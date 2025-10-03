using CqrsEvent.Application.Dtos;
using CqrsEvent.Application.Interfaces;
using MediatR;

namespace CqrsEvent.Application.Queries.GetAllEvents;

public class GetAllEventHandler : IRequestHandler<GetAllEventQuery, ICollection<EventDto>>
{
    private readonly IEventReadRepository _readRepo;

    public GetAllEventHandler(IEventReadRepository repo)
    {
        _readRepo = repo;
    }

    public async Task<ICollection<EventDto>> Handle(GetAllEventQuery request, CancellationToken cancellationToken)
    {
        var events = await _readRepo.GetAllAsync();
        var eventDtos = events.Select(e => new EventDto
        {
            Id = e.Id,
            Name = e.Name,
            Date = e.Date,
            Time = e.Time,
            Venue = e.Venue,
            City = e.City,
            Country = e.Country,
            Organizer = e.Organizer,
            TicketPrice = e.TicketPrice,
            Category = e.Category,
            Description = e.Description
        }).ToList();

        return eventDtos;
    }
}