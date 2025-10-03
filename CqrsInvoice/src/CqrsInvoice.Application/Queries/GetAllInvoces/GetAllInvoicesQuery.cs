using CqrsInvoice.Application.Dtos;
using MediatR;

namespace CqrsInvoice.Application.Queries.GetAllInvoces;

public record  GetAllInvoiceQuery() : IRequest<ICollection<InvoiceDto>>;
