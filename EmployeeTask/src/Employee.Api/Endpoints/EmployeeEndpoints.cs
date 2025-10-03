using Employee.Application.Dtos;
using Employee.Application.Services;

namespace Employee.Api.Endpoints;

public static class EmployeeEndpoints
{
    public static RouteGroupBuilder MapEmployeeEndpoints(this  IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("v1/api/employees")
                          .WithTags("Employees");

        group.MapPost("/", async (IEmployeeService service, EmployeeCreateDto dto) =>
        {
            var createId = await service.AddAsync(dto);
            return createId;

        });


        group.MapGet("/{id:int}", async (IEmployeeService service, int id) =>
        {
            var employee = await service.GetByIdAsync(id);
            return employee;
        });

        group.MapGet("/", async (IEmployeeService service) =>
        {
            var employees = await service.GetAllAsync();
            return Results.Ok(employees);

        });


        group.MapPut("/{id:int}", async (IEmployeeService service, int id, EmployeeUpdateDto dto) =>
        {
            await service.UpdateAsync(id, dto);
        });


        group.MapDelete("/{id:int}", async (IEmployeeService service, int id) =>
        {
            await service.DeleteAsync(id);
        });

        return group;
    }
}
