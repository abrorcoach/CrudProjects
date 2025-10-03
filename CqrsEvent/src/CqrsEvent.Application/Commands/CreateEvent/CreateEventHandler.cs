using CqrsEvent.Application.Interfaces;
using CqrsEvent.Domain.Entities;
using MediatR;

namespace CqrsEvent.Application.Commands.CreateEvent;

public class CreateEventHandler : IRequestHandler<CreateEventCommand, int>
{
    private readonly IEventWriteRepository _writeRepo;

    public CreateEventHandler(IEventWriteRepository repo)
    {
        _writeRepo = repo;
    }

    public async Task<int> Handle(CreateEventCommand request, CancellationToken cancellationToken)
    {
        var entity = new Event
        {
            Name = request.Name,
            Date = request.Date,
            Time = request.Time,
            Venue = request.Venue,
            City = request.City,
            Country = request.Country,
            Organizer = request.Organizer,
            TicketPrice = request.TicketPrice,
            Category = request.Category,
            Description = request.Description
        };

        var eventId = await _writeRepo.AddAsync(entity);
        return eventId;
    }
}
