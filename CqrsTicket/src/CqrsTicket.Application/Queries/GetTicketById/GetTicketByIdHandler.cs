using CqrsTicket.Application.Dtos;
using CqrsTicket.Application.Interfaces;
using MediatR;

namespace CqrsTicket.Application.Queries.GetTicketById;

public class GetTicketByIdHandler : IRequestHandler<GetTicketByIdQuery, TicketDto>
{
    private readonly ITicketReadRepository _readRepo;

    public GetTicketByIdHandler(ITicketReadRepository readRepo)
    {
        _readRepo = readRepo;
    }

    public async Task<TicketDto> Handle(GetTicketByIdQuery request, CancellationToken cancellationToken)
    {
        var ticket = await _readRepo.GetByIdAsync(request.Id);

        if (ticket == null)
        {
            throw new Exception($"Ticket with ID {request.Id} not found");
        }

        var ticketDto = new TicketDto
        {
            Id = ticket.Id,
            TicketNumber = ticket.TicketNumber,
            EventId = ticket.EventId,
            SeatNumber = ticket.SeatNumber,
            Price = ticket.Price,
            DateIssued = ticket.DateIssued,
            ValidUntil = ticket.ValidUntil,
            Status = ticket.Status,
            CustomerName = ticket.CustomerName,
            Venue = ticket.Venue,
            Barcode = ticket.Barcode
        };

        return ticketDto;
    }
}
