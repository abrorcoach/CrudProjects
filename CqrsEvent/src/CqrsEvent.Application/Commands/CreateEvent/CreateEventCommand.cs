using MediatR;

namespace CqrsEvent.Application.Commands.CreateEvent;

public record CreateEventCommand(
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
) : IRequest<int>;
