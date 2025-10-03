using CqrsTicket.Application.Interfaces;
using CqrsTicket.Domain.Entities;
using MediatR;

namespace CqrsTicket.Application.Commands.UpdateTicket;

public class UpdateTicketHandler : IRequestHandler<UpdateTicketCommand>
{
    private readonly ITicketWriteRepository _writeRepo;

    public UpdateTicketHandler(ITicketWriteRepository repo)
    {
        _writeRepo = repo;
    }

    public async Task Handle(UpdateTicketCommand request, CancellationToken cancellationToken)
    {
        var entity = new Ticket
        {
            Id = request.Id,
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

        await _writeRepo.UpdateAsync(entity);
    }
}
