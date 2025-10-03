using CqrsInvoice.Application.Interfaces;
using CqrsInvoice.Domain.Entities;
using MediatR;

namespace CqrsInvoice.Application.Commands.CreateInvoice;

public class CreateInvoiceHandler : IRequestHandler<CreateInvoiceCommand, int>
{
    private readonly IInvoiceWriteRepository _writeRepo;

    public CreateInvoiceHandler(IInvoiceWriteRepository repo)
    {
        _writeRepo = repo;
    }

    public async Task<int> Handle(CreateInvoiceCommand request, CancellationToken cancellationToken)
    {
        var entity = new Invoice
        {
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

        var invoiceId = await _writeRepo.AddAsync(entity);

        return invoiceId;

    }
}
