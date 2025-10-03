using CqrsInvoice.Application.Dtos;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CqrsInvoice.Application.Queries.GetInvoiceById;

public record GetInvoiceByIdQuery(int Id) : IRequest<InvoiceDto>;
