using CqrsTicket.Application.Dtos;
using CqrsTicket.Application.Interfaces;
using MediatR;

namespace CqrsTicket.Application.Queries.GetAllTickets;

public class GetAllTicketHandler : IRequestHandler<GetAllTicketQuery, ICollection<TicketDto>>
{
    private readonly ITicketReadRepository _readRepo;

    public GetAllTicketHandler(ITicketReadRepository repo)
    {
        _readRepo = repo;
    }

    public async Task<ICollection<TicketDto>> Handle(GetAllTicketQuery request, CancellationToken cancellationToken)
    {
        var tickets = await _readRepo.GetAllAsync();
        var ticketDtos = tickets.Select(t => new TicketDto
        {
            Id = t.Id,
            TicketNumber = t.TicketNumber,
            EventId = t.EventId,
            SeatNumber = t.SeatNumber,
            Price = t.Price,
            DateIssued = t.DateIssued,
            ValidUntil = t.ValidUntil,
            Status = t.Status,
            CustomerName = t.CustomerName,
            Venue = t.Venue,
            Barcode = t.Barcode
        }).ToList();

        return ticketDtos;
    }
}