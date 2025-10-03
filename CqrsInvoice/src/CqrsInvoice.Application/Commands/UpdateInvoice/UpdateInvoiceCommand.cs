using MediatR;

namespace CqrsInvoice.Application.Commands.UpdateInvoice;


public record UpdateInvoiceCommand(
    int Id,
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
) : IRequest;
