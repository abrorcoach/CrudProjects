using CqrsEvent.Application.Interfaces;
using CqrsEvent.Domain.Entities;
using MediatR;

namespace CqrsEvent.Application.Commands.DeleteEvent;

public class DeleteEventHandler : IRequestHandler<DeleteEventCommand>
{
    private readonly IEventWriteRepository _writeRepo;

    public DeleteEventHandler(IEventWriteRepository repo)
    {
        _writeRepo = repo;
    }

    public async Task Handle(DeleteEventCommand request, CancellationToken cancellationToken)
    {
        var entity = new Event { Id = request.Id };
        await _writeRepo.DeleteAsync(entity);
    }
}
