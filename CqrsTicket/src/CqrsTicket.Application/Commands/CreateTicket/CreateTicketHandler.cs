using CqrsTicket.Application.Interfaces;
using CqrsTicket.Domain.Entities;
using MediatR;

namespace CqrsTicket.Application.Commands.CreateTicket;

public class CreateTicketHandler : IRequestHandler<CreateTicketCommand, int>
{
    private readonly ITicketWriteRepository _writeRepo;

    public CreateTicketHandler(ITicketWriteRepository repo)
    {
        _writeRepo = repo;
    }

    public async Task<int> Handle(CreateTicketCommand request, CancellationToken cancellationToken)
    {
        var entity = new Ticket
        {
            TicketNumber = request.TicketNumber,
            EventId = request.EventId,
            SeatNumber = request.SeatNumber,
            Price = request.Price,
            DateIssued = request.DateIssued,
            ValidUntil = request.ValidUntil,
            Status = request.Status,
            CustomerName = request.CustomerName,
            Venue = request.Venue,
            Barcode = request.Barcode
        };

        var ticketId = await _writeRepo.AddAsync(entity);
        return ticketId;
    }
}
