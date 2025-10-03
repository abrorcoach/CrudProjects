using CqrsInvoice.Application.Interfaces;
using CqrsInvoice.Domain.Entities;
using MediatR;

namespace CqrsInvoice.Application.Commands.UpdateInvoice;

public class UpdateInvoiceCommandHandler : IRequestHandler<UpdateInvoiceCommand>
{
    private readonly IInvoiceWriteRepository _writeRepo;

    public UpdateInvoiceCommandHandler(IInvoiceWriteRepository repo)
    {
        _writeRepo = repo;
    }

    public async Task Handle(UpdateInvoiceCommand request, CancellationToken cancellationToken)
    {
        var entity = new Invoice
        {
            Id = request.Id,
            InvoiceNumber = request.InvoiceNumber,
            DateIssued = request.DateIssued,
            DueDate = request.DueDate,
            TotalAmount = request.TotalAmount,
            PaidAmount = request.PaidAmount,
            Status = request.Status,
            CustomerName = request.CustomerName,
            CustomerAddress = request.CustomerAddress,
            Notes = request.Notes,
            Tax = request.Tax
        };

        await _writeRepo.UpdateAsync(entity);
    }
}
