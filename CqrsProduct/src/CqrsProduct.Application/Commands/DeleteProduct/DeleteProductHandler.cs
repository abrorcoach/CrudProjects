using CqrsProduct.Application.Interfaces;
using CqrsProduct.Domain.Entities;
using MediatR;

namespace CqrsProduct.Application.Commands.DeleteProduct;

public class DeleteProductHandler : IRequestHandler<DeleteProductCommand>
{
    private readonly IProductWriteRepository _writeRepo;

    public DeleteProductHandler(IProductWriteRepository repo)
    {
        _writeRepo = repo;
    }

    public async Task Handle(DeleteProductCommand request, CancellationToken cancellationToken)
    {
        var entity = new Product { Id = request.Id };
        await _writeRepo.DeleteAsync(entity);
    }
}
