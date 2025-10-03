using CqrsRestaurant.Application.Interfaces;
using CqrsRestaurant.Domain.Entities;
using MediatR;

namespace CqrsRestaurant.Application.Commands.DeleteRestaurant;

public class DeleteRestaurantHandler : IRequestHandler<DeleteRestaurantCommand>
{
    private readonly IRestaurantWriteRepository _writeRepo;

    public DeleteRestaurantHandler(IRestaurantWriteRepository repo)
    {
        _writeRepo = repo;
    }

    public async Task Handle(DeleteRestaurantCommand request, CancellationToken cancellationToken)
    {
        var entity = new Restaurant { Id = request.Id };
        await _writeRepo.DeleteAsync(entity);
    }
}
