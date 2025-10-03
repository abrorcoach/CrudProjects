using CqrsEvent.Application.Dtos;
using CqrsEvent.Application.Interfaces;
using MediatR;

namespace CqrsEvent.Application.Queries.GetEventById;

public class GetEventByIdHandler : IRequestHandler<GetEventByIdQuery, EventDto>
{
    private readonly IEventReadRepository _readRepo;

    public GetEventByIdHandler(IEventReadRepository readRepo)
    {
        _readRepo = readRepo;
    }

    public async Task<EventDto> Handle(GetEventByIdQuery request, CancellationToken cancellationToken)
    {
        var events = await _readRepo.GetByIdAsync(request.Id);

        if (events == null)
        {
        throw new Exception($"Event with ID {request.Id} not found");
    }

    var eventDto = new EventDto
        {
            Id = events.Id,
            Name = events.Name,
            Date = events.Date,
            Time = events.Time,
            Venue = events.Venue,
            City = events.City,
            Country = events.Country,
            Organizer = events.Organizer,
            TicketPrice = events.TicketPrice,
            Category = events.Category,
            Description = events.Description
    };

        return eventDto;
    }
}
