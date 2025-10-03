using CqrsPayment.Application.Interfaces;
using CqrsPayment.Domain.Entities;
using MediatR;

namespace CqrsPayment.Application.Commands.DeletePayment;

public class DeletePaymentHandler : IRequestHandler<DeletePaymentCommand>
{
    private readonly IPaymentWriteRepository _writeRepo;

    public DeletePaymentHandler(IPaymentWriteRepository repo)
    {
        _writeRepo = repo;
    }

    public async Task Handle(DeletePaymentCommand request, CancellationToken cancellationToken)
    {
        var entity = new Payment { PaymentId = request.PaymentId };
        await _writeRepo.DeleteAsync(entity);
    }
}