using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CqrsInvoice.Application.Commands.CreateInvoice;

public record CreateInvoiceCommand(
    string InvoiceNumber,
    DateTime DateIssued,
    DateTime DueDate,
    double TotalAmount,
    double PaidAmount,
    string Status,
    string CustomerName,
    string CustomerAddress,
    string Notes,
    double Tax
) : IRequest<int>;
