using CqrsInvoice.Application.Dtos;
using CqrsInvoice.Application.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CqrsInvoice.Application.Queries.GetInvoiceById;

public class GetInvoiceByIdHandler : IRequestHandler<GetInvoiceByIdQuery, InvoiceDto>
{
    private readonly IInvoiceReadRepository _readRepo;

    public GetInvoiceByIdHandler(IInvoiceReadRepository readRepo)
    {
        _readRepo = readRepo;
    }

    public async Task<InvoiceDto> Handle(GetInvoiceByIdQuery request, CancellationToken cancellationToken)
    {
        var invoice = await _readRepo.GetByIdAsync(request.Id);

        if (invoice == null)
        {
            throw new Exception($"Invoice with ID {request.Id} not found");
        }

        var invoiceDto = new InvoiceDto
        {
            Id = invoice.Id,
            InvoiceNumber = invoice.InvoiceNumber,
            DateIssued = invoice.DateIssued,
            DueDate = invoice.DueDate,
            TotalAmount = invoice.TotalAmount,
            PaidAmount = invoice.PaidAmount,
            Status = invoice.Status,
            CustomerName = invoice.CustomerName,
            CustomerAddress = invoice.CustomerAddress,
            Notes = invoice.Notes,
            Tax = invoice.Tax
        };

        return invoiceDto;
    }
}
