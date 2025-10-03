using CqrsInvoice.Application.Interfaces;
using CqrsInvoice.Domain.Entities;
using MediatR;

namespace CqrsInvoice.Application.Commands.DeleteInvoice;

public class DeleteInvoiceCommandHandler : IRequestHandler<DeleteInvoiceCommand>
{
    private readonly IInvoiceWriteRepository _writeRepo;

    public DeleteInvoiceCommandHandler(IInvoiceWriteRepository repo)
    {
        _writeRepo = repo;
    }

    public async Task Handle(DeleteInvoiceCommand request, CancellationToken cancellationToken)
    {
        var entity = new Invoice { Id = request.Id };
        await _writeRepo.DeleteAsync(entity);

    }
}
