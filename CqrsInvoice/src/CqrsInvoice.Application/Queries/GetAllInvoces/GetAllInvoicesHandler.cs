using CqrsInvoice.Application.Dtos;
using CqrsInvoice.Application.Interfaces;
using MediatR;

namespace CqrsInvoice.Application.Queries.GetAllInvoces;

public class GetAllInvoicesHandler : IRequestHandler<GetAllInvoiceQuery, ICollection<InvoiceDto>>
{
    private readonly IInvoiceReadRepository _readRepo;

    public GetAllInvoicesHandler(IInvoiceReadRepository repo)
    {
        _readRepo = repo;
    }

    public async Task<ICollection<InvoiceDto>> Handle(GetAllInvoiceQuery request, CancellationToken cancellationToken)
    {
        var invoices = await _readRepo.GetAllAsync();
        var invoiceDtos = invoices.Select(i => new InvoiceDto
        {
            Id = i.Id,
            InvoiceNumber = i.InvoiceNumber,
            DateIssued = i.DateIssued,
            DueDate = i.DueDate,
            TotalAmount = i.TotalAmount,
            PaidAmount = i.PaidAmount,
            Status = i.Status,
            CustomerName = i.CustomerName,
            CustomerAddress = i.CustomerAddress,
            Notes = i.Notes,
            Tax = i.Tax
        }).ToList();

        return invoiceDtos;
    }
}
