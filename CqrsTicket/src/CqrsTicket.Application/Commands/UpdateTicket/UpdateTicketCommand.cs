using MediatR;

namespace CqrsTicket.Application.Commands.UpdateTicket;

public record UpdateTicketCommand(
    int Id,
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
) : IRequest;
