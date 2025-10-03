using MediatR;

namespace CqrsInvoice.Application.Commands.DeleteInvoice;

public record DeleteInvoiceCommand(int Id) : IRequest;
