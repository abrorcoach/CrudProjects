using MediatR;

namespace CqrsEvent.Application.Commands.UpdateEvent;

public record UpdateEventCommand(
    int Id,
    string Name,
    DateTime Date,
    TimeSpan Time,
    string Venue,
    string City,
    string Country,
    string Organizer,
    double TicketPrice,
    string Category,
    string Description
) : IRequest;
