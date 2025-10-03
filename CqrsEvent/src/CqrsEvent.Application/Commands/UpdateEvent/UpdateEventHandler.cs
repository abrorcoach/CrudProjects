using CqrsEvent.Application.Interfaces;
using CqrsEvent.Domain.Entities;
using MediatR;

namespace CqrsEvent.Application.Commands.UpdateEvent;

public class UpdateEventHandler : IRequestHandler<UpdateEventCommand>
{
    private readonly IEventWriteRepository _writeRepo;

    public UpdateEventHandler(IEventWriteRepository repo)
    {
        _writeRepo = repo;
    }

    public async Task Handle(UpdateEventCommand request, CancellationToken cancellationToken)
    {
        var entity = new Event
        {
            Id = request.Id,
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

        await _writeRepo.UpdateAsync(entity);
    }
}
