using Employee.Application.Dtos;

namespace Employee.Application.Services;

public interface IEmployeeService
{
    Task<int> AddAsync(EmployeeCreateDto employeeCreateDto);
    Task<ICollection<EmployeeGetDto>> GetAllAsync();
    Task<EmployeeGetDto> GetByIdAsync(int employeeId);
    Task DeleteAsync(int employeeId);
    Task UpdateAsync(int employeeId, EmployeeUpdateDto employeeUpdateDto);
}