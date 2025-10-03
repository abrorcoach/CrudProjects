using CqrsTicket.Application.Interfaces;
using CqrsTicket.Domain.Entities;
using MediatR;

namespace CqrsTicket.Application.Commands.DeleteTicket;

public class DeleteTicketHandler : IRequestHandler<DeleteTicketCommand>
{
    private readonly ITicketWriteRepository _writeRepo;

    public DeleteTicketHandler(ITicketWriteRepository repo)
    {
        _writeRepo = repo;
    }

    public async Task Handle(DeleteTicketCommand request, CancellationToken cancellationToken)
    {
        var entity = new Ticket { Id = request.Id };
        await _writeRepo.DeleteAsync(entity);
    }
}