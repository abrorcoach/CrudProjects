using RestaurantTask.Application.Dtos;
using RestaurantTask.Application.Services;

namespace RestaurantTask.Api.Endpoints;

public static class RestaurantEndpoints
{
    public static RouteGroupBuilder MapRestaurantEndpoints(this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("v1/api/restaurants")
                          .WithTags("restaurants");

        group.MapPost("/", async (IRestaurantService service, RestaurantCreateDto dto) =>
        {
            var createId = await service.AddAsync(dto);
            return createId;

        });


        group.MapGet("/{id:int}", async (IRestaurantService service, int id) =>
        {
            var res = await service.GetByIdAsync(id);
            return res;
        });

        group.MapGet("/", async (IRestaurantService service) =>
        {
            var employees = await service.GetAllAsync();
            return Results.Ok(employees);

        });


        group.MapPut("/{id:int}", async (IRestaurantService service, int id, RestaurantUpdateDto dto) =>
        {
            await service.UpdateAsync(id, dto);
        });


        group.MapDelete("/{id:int}", async (IRestaurantService service, int id) =>
        {
            await service.DeleteAsync(id);
        });

        return group;
    }
}
