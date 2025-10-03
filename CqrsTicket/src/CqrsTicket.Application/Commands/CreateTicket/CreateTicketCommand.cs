using MediatR;

namespace CqrsTicket.Application.Commands.CreateTicket;

public record CreateTicketCommand(
    string TicketNumber,
    int EventId,
    string SeatNumber,
    double Price,
    DateTime DateIssued,
    DateTime ValidUntil,
    string Status,
    string CustomerName,
    string Venue,
    string Barcode
) : IRequest<int>;
